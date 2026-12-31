
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using DotNetEnv;
using MinAPISeparateFile;

var builder = WebApplication.CreateBuilder(args);

// Chargement facultatif du fichier .env local
var envPath = Path.GetFullPath(
    Path.Combine(builder.Environment.ContentRootPath, "../frontend/.env")
);

if (File.Exists(envPath))
{
    Env.Load(envPath);
}

builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);

string key = Environment.GetEnvironmentVariable("SECRET_KEY")
    ?? throw new Exception("SECRET_KEY est introuvable. Vérifie la configuration.");

// =======================
// SERVICES
// =======================


builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<PatientRepository>();
builder.Services.AddScoped<NoteRepository>();
builder.Services.AddScoped<PrescriptionRepository>();
builder.Services.AddScoped<VisiteurInfos>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "api",

            ValidateAudience = true,
            ValidAudience = "api",

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key))
        };

        options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                context.Token = context.Request.Cookies["jwt"];
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            error = "Une erreur est survenue."
        });
    });
});



app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

 // ENDPOINTS PATIENTS

PatientEndpoints.Map(app);

 // AUTHENTIFICATION

app.MapPost("/login", (Login l, UserRepository repo, JwtService jwt, HttpContext context) =>
{
    var user = repo.Connexion(l.login, l.mdp);

    if (user == null)
        return Results.Unauthorized();

    var token = jwt.GenerateToken(user);

    context.Response.Cookies.Append("jwt", token, new CookieOptions
    {
        HttpOnly = true,
        SameSite = SameSiteMode.Strict,
        Expires = DateTimeOffset.UtcNow.AddHours(2)
    });

    return Results.Ok(new
    {
         user
    });
});

 // VISITEURS

app.MapGet("/listeSpecialistes",
    async (VisiteurInfos repo) =>
       await repo.getSpecialites());

 // UTILISATEUR CONNECTÉ

app.MapGet("/api/me",
    (ClaimsPrincipal user, UserRepository repo) =>
{
    var login = user.FindFirstValue(ClaimTypes.NameIdentifier);

    if (login is null)
        return Results.Unauthorized();

    return repo.Userlogged(login);

}).RequireAuthorization();

app.Run();