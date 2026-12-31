using Npgsql;
using BCrypt.Net;

public class UserRepository
{
   public Login? Connexion(string email, string mdp)
{
    using var con = DbConnection.GetConnection();
    con.Open();

    using var cmd = new NpgsqlCommand(
        @"SELECT
            u.usr_login,
            u.usr_mdp,
            s.spe_role_spe,
            p.pml_nom,
            p.pml_prenom
          FROM T_USER_USR as u
          JOIN t_personnel_medical_pml as p ON p.id_usr_pml = u.id_usr
          JOIN t_specialisation_spe as s ON s.id_spe = p.id_spe_pml
          WHERE u.usr_login = @mail",
        con
    );

    cmd.Parameters.AddWithValue("@mail", email);

    using var reader = cmd.ExecuteReader();

    if (!reader.Read())
        return null;

    string hash = reader.GetString(1).Trim();

if (string.IsNullOrWhiteSpace(hash) || !hash.StartsWith("$2"))
    return null;

bool isValid = BCrypt.Net.BCrypt.Verify(mdp.Trim(), hash);

    if (!isValid)
        return null;

    return new Login
    {
        login = reader.GetString(0).Trim(),
        role = reader.GetString(2).Trim(),
        nom = reader.GetString(3).Trim(),
        prenom = reader.GetString(4).Trim()
    };
}


   public IResult Userlogged(string login)
{
    using var con = DbConnection.GetConnection();
    con.Open();

    using var cmd = new NpgsqlCommand(
        @"SELECT u.usr_login,
                 p.pml_nom,
                 p.pml_prenom,
                 p.pml_telephone,
                 s.spe_role_spe
          FROM t_user_usr u
          JOIN t_personnel_medical_pml p ON p.id_usr_pml = u.id_usr
          JOIN t_specialisation_spe s ON s.id_spe = p.id_spe_pml
          WHERE u.usr_login = @login", con);

    cmd.Parameters.AddWithValue("@login", login);

    using var reader = cmd.ExecuteReader();

    if (!reader.Read())
        return Results.NotFound();

    return Results.Ok(new
    {
        login = reader["usr_login"].ToString(),
        nom = reader["pml_nom"].ToString(),
        prenom = reader["pml_prenom"].ToString(),
        telephone = reader["pml_telephone"].ToString(),
        role = reader["spe_role_spe"].ToString()
    });
}
}