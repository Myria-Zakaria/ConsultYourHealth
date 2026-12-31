namespace MinAPISeparateFile;

public static class PatientEndpoints
{
    public static void Map(WebApplication app)
    {


        // =======================
        // PATIENTS
        // =======================

        app.MapPost("/ajouterPatient",
            (PatientRepository repo, NouveauPatientRequest req) =>
                repo.AddPatient(req.NewPatient, req.NewContact))
            .RequireAuthorization();

        app.MapGet("/listePatients",
         async (PatientRepository repo) =>
                await repo.GetPatients())
            .RequireAuthorization();

        app.MapGet("/totalPatients",
          async (PatientRepository repo) =>
             await repo.TotalPatients())
             .RequireAuthorization();

  app.MapGet("/totalRDV",
          async (PatientRepository repo) =>
              await repo.TotalRDV())
             .RequireAuthorization();


  app.MapGet("/listeRDV",
          async (PatientRepository repo) =>
             await repo.ListeRDV())
             .RequireAuthorization();

 app.MapGet("/listeRDVAVenir/{Username}",
          async (PatientRepository repo, String Username) =>
             Results.Ok(await repo.RDVaVenir(Username)))
             .RequireAuthorization();

        app.MapGet("/infosPatient/{idPatient}",
            async (PatientRepository repo, int idPatient) =>
        {
            var result = await repo.InfosPatient(idPatient);

            if (result is null)
                return Results.NotFound();

            return Results.Ok(new
            {
                patient = result.Value.patient,
                contact = result.Value.contact
            });

        }).RequireAuthorization();


        // =======================
        // MODIFICATIONS PATIENT
        // =======================

        app.MapPut("/modifierInfosPatient/{idPatient}",
            async (PatientRepository repo, int idPatient, Patient p) =>
                await repo.UpdatePatient(idPatient, p))
            .RequireAuthorization();

        app.MapPut("/modifierContactUrgence/{idPatient}",
            async (PatientRepository repo, int idPatient, ContactUrgence u) =>
                await repo.UpdateContactUrg(idPatient, u))
            .RequireAuthorization();

        app.MapPut("/modifierAntecedents/{idPatient}",
            async (PatientRepository repo, int idPatient, Patient p) =>
                await repo.UpdateAntecedent(idPatient, p))
            .RequireAuthorization();

        app.MapPut("/softDelete/{idPatient}",
            async (PatientRepository repo, int idPatient) =>
                await repo.SoftDelete(idPatient)).RequireAuthorization();


        // =======================
        // NOTES
        // =======================

        app.MapPost("/ajouterNote/{idPatient}",
            async (NoteRepository repo, int idPatient, Note n) =>
                await repo.AddNote(idPatient, n))
            .RequireAuthorization();

        app.MapGet("/listeNotesPatient/{idPatient}",
            async (NoteRepository repo, int idPatient) =>
                await repo.GetNotes(idPatient))
            .RequireAuthorization();

        // =======================
        // PRESCRIPTIONS
        // =======================

        app.MapPost("/ajouterPrescription/{idPatient}",
            async (PrescriptionRepository repo, int idPatient, Prescription p) =>
                await repo.AddPrescriptions(idPatient, p))
            .RequireAuthorization();

        app.MapGet("/listePrescriptionsPatient/{idPatient}",
            async (PrescriptionRepository repo, int idPatient) =>
                await repo.PatientsPrescriptionsActives(idPatient))
            .RequireAuthorization();

        app.MapGet("/GestionPatient",
     async (PatientRepository repo) =>
             await repo.GetPatients())
             .RequireAuthorization();


    }
    public record NouveauPatientRequest(
    Patient NewPatient,
    ContactUrgence NewContact
    );
}