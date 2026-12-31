using Npgsql;

public class PatientRepository
{
    public async Task<List<Patient>> GetPatients()
    {
        var list = new List<Patient>();

        await using var con = DbConnection.GetConnection();
        await con.OpenAsync();

        await using var cmd = new NpgsqlCommand(
            @"SELECT id_patient_pat,
            pat_nom,
                    pat_groupe_sanguin_gsn,
                    pat_prenom,
                    pat_sexe,
                    pat_email,
                    pat_numero,
                    EXTRACT(YEAR FROM AGE(CURRENT_DATE, pat_naissance))::INTEGER AS age,
                    pat_adresse
            FROM T_PATIENT_PAT
            WHERE pat_etat = 'A'", con);

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new Patient
            {
                idPatient = reader["id_patient_pat"] == DBNull.Value ? 0 : Convert.ToInt32(reader["id_patient_pat"]),
                nom = reader["pat_nom"] == DBNull.Value ? "" : reader["pat_nom"].ToString() ?? "",
                prenom = reader["pat_prenom"] == DBNull.Value ? "" : reader["pat_prenom"].ToString() ?? "",
                numero = reader["pat_numero"] == DBNull.Value ? "" : reader["pat_numero"].ToString() ?? "",
                adresse = reader["pat_adresse"] == DBNull.Value ? "" : reader["pat_adresse"].ToString() ?? "",
                age = reader["age"] == DBNull.Value ? 0 : Convert.ToInt32(reader["age"]),
                sexe = reader["pat_sexe"] == DBNull.Value ? "" : reader["pat_sexe"].ToString() ?? "",
                courriel = reader["pat_email"] == DBNull.Value ? "" : reader["pat_email"].ToString() ?? "",
                groupeSanguin = reader["pat_groupe_sanguin_gsn"] == DBNull.Value ? "" : reader["pat_groupe_sanguin_gsn"].ToString() ?? ""
            });
        }

        return list;
    }

    public async Task<(Patient patient, ContactUrgence contact)?> InfosPatient(int id)
    {
        using var con = DbConnection.GetConnection();
        await con.OpenAsync();

        using var cmd = new NpgsqlCommand(@"
        SELECT
            d.dpt_allergies_medicamenteuses,
            d.dpt_antecedent,
            d.dpt_allergies_alimentaires,
            d.dpt_suivi_traitement,
            d.dpt_maladie_genetique,
            p.id_patient_pat,
            p.pat_nom,
            p.pat_prenom,
            p.pat_numero_dossier,
            p.pat_groupe_sanguin_gsn,
            EXTRACT(YEAR FROM AGE(CURRENT_DATE::TIMESTAMP, p.pat_naissance::TIMESTAMP))::INTEGER AS age,
            p.pat_naissance,
            p.pat_sexe,
            p.pat_email,
            p.pat_numero,
            p.pat_adresse,
            u.urc_prenom,
            u.urc_nom,
            u.urc_telephone,
            u.urc_mail
        FROM T_PATIENT_PAT p
        LEFT JOIN T_URGENCE_CONTACT_URC u
            ON u.id_patient_urc = p.id_patient_pat
        LEFT JOIN T_DOSSIER_PATIENT_DPT d
            ON d.id_patient_dpt = p.id_patient_pat
        WHERE p.id_patient_pat = @id", con);

        cmd.Parameters.AddWithValue("@id", id);

        using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            throw new InvalidOperationException("Patient not found");

        var patient = new Patient
        {
            idPatient = reader["id_patient_pat"] == DBNull.Value ? 0 : Convert.ToInt32(reader["id_patient_pat"]),

            nom = reader["pat_nom"] == DBNull.Value ? "" : reader["pat_nom"].ToString()!,
            prenom = reader["pat_prenom"] == DBNull.Value ? "" : reader["pat_prenom"].ToString()!,

            naissance = reader["pat_naissance"] == DBNull.Value ? null : (DateOnly?)reader["pat_naissance"],

            age = reader["age"] == DBNull.Value ? 0 : Convert.ToInt32(reader["age"]),
            sexe = reader["pat_sexe"] == DBNull.Value ? "" : reader["pat_sexe"].ToString()!,
            numeroDossier = reader["pat_numero_dossier"] == DBNull.Value ? "" : reader["pat_numero_dossier"].ToString()!,
            groupeSanguin = reader["pat_groupe_sanguin_gsn"] == DBNull.Value ? "" : reader["pat_groupe_sanguin_gsn"].ToString()!,
            courriel = reader["pat_email"] == DBNull.Value ? "" : reader["pat_email"].ToString()!,
            numero = reader["pat_numero"] == DBNull.Value ? "" : reader["pat_numero"].ToString()!,
            adresse = reader["pat_adresse"] == DBNull.Value ? "" : reader["pat_adresse"].ToString()!,
            operations_subies = reader["dpt_antecedent"] == DBNull.Value ? "" : reader["dpt_antecedent"].ToString()!,
            maladie_genetique = reader["dpt_maladie_genetique"] == DBNull.Value ? "" : reader["dpt_maladie_genetique"].ToString()!,
            allergie_m = reader["dpt_allergies_medicamenteuses"] == DBNull.Value ? "" : reader["dpt_allergies_medicamenteuses"].ToString()!,
            allergie_a = reader["dpt_allergies_alimentaires"] == DBNull.Value ? "" : reader["dpt_allergies_alimentaires"].ToString()!,
            suivi_traitement = reader["dpt_suivi_traitement"] == DBNull.Value ? "" : reader["dpt_suivi_traitement"].ToString()!
        };

        var contact = new ContactUrgence
        {
            nom = reader["urc_nom"] == DBNull.Value ? "" : reader["urc_nom"].ToString()!,
            courriel = reader["urc_mail"] == DBNull.Value ? "" : reader["urc_mail"].ToString()!,
            numero = reader["urc_telephone"] == DBNull.Value ? "" : reader["urc_telephone"].ToString()!,
            prenom = reader["urc_prenom"] == DBNull.Value ? "" : reader["urc_prenom"].ToString()!,
        };

        return (patient, contact);
    }
    public async Task AddPatient(Patient p, ContactUrgence contact)
    {
        using var con = DbConnection.GetConnection();
        await con.OpenAsync();

        using var cmd = new NpgsqlCommand(
        @"SELECT ajout_patient(
            @nom,  @prenom, @naissance,@sexe, @numero,  @email, @adresse, @groupeSanguin, @allergieA,  @allergieM, @antecedent,
            @suivi, @contactNom,@contactPrenom, @contactTel, @contactMail,@contactAdresse)", con);

        cmd.Parameters.AddWithValue("@nom", p.nom);
        cmd.Parameters.AddWithValue("@prenom", p.prenom);
        cmd.Parameters.AddWithValue("@naissance", (object?)p.naissance ?? DBNull.Value);

        cmd.Parameters.AddWithValue("@sexe", p.sexe);
        cmd.Parameters.AddWithValue("@numero", p.numero);
        cmd.Parameters.AddWithValue("@email", p.courriel);
        cmd.Parameters.AddWithValue("@adresse", p.adresse);
        cmd.Parameters.AddWithValue("@groupesanguin", p.groupeSanguin);

        cmd.Parameters.AddWithValue("@allergieA", p.allergie_a);
        cmd.Parameters.AddWithValue("@allergieM", p.allergie_m);
        cmd.Parameters.AddWithValue("@antecedent", p.operations_subies);
        cmd.Parameters.AddWithValue("@suivi", p.suivi_traitement);

        cmd.Parameters.AddWithValue("@contactNom", contact.nom);
        cmd.Parameters.AddWithValue("@contactPrenom", contact.prenom);
        cmd.Parameters.AddWithValue("@contactTel", contact.numero);
        cmd.Parameters.AddWithValue("@contactMail", contact.courriel);
        cmd.Parameters.AddWithValue("@contactAdresse", contact.adresse);

        int idPatient = Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<IResult> UpdatePatient(int id, Patient p)
    {
        using var con = DbConnection.GetConnection();
        await con.OpenAsync();

        using var cmd = new NpgsqlCommand(@"
            UPDATE T_PATIENT_PAT
            SET pat_nom=@nom,
                pat_prenom=@prenom,
                pat_naissance=@naissance,
                pat_sexe=@sexe,
                pat_email=@mail,
                pat_numero=@num,
                pat_adresse = @adresse
            WHERE id_patient_pat=@id", con);

        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@nom", p.nom);
        cmd.Parameters.AddWithValue("@prenom", p.prenom);

        // Même correction que dans AddPatient : DateOnly? nullable -> DBNull.Value si null.
        cmd.Parameters.AddWithValue("@naissance", (object?)p.naissance ?? DBNull.Value);

        cmd.Parameters.AddWithValue("@sexe", p.sexe);
        cmd.Parameters.AddWithValue("@mail", p.courriel);
        cmd.Parameters.AddWithValue("@num", p.numero);
        cmd.Parameters.AddWithValue("@adresse", p.adresse);

        int rowsAffected = await cmd.ExecuteNonQueryAsync();

        if (rowsAffected == 0)
            return Results.NotFound($"Aucun patient trouvé avec l'id {id}.");

        return Results.Ok($"Infos {id} mis à jour avec succès.");
    }

    public async Task<IResult> UpdateContactUrg(int id, ContactUrgence u)
    {
        using var con = DbConnection.GetConnection();
        await con.OpenAsync();

        using var cmd = new NpgsqlCommand(@"
        SELECT modifier_contact_urgence(
            @id,
            @nom,
            @prenom,
            @numero,
            @courriel
        )", con);

        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@courriel", u.courriel ?? "");
        cmd.Parameters.AddWithValue("@numero", u.numero ?? "");
        cmd.Parameters.AddWithValue("@nom", u.nom ?? "");
        cmd.Parameters.AddWithValue("@prenom", u.prenom ?? "");

        await cmd.ExecuteNonQueryAsync();

        return Results.Ok($"Contact d'urgence {id} mis à jour avec succès.");
    }

    // Mise à jour des antécédents médicaux d'un patient
    public async Task<IResult> UpdateAntecedent(int id, Patient p)
    {
        using var con = DbConnection.GetConnection();
        await con.OpenAsync();

        using var cmd = new NpgsqlCommand(@"
        SELECT modifier_antecedents(
            @id,
            @allergie_a,
            @allergie_m,
            @operations_subies,
            @suivi_traitement
        )", con);

        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@allergie_a", p.allergie_a ?? "");
        cmd.Parameters.AddWithValue("@allergie_m", p.allergie_m ?? "");
        cmd.Parameters.AddWithValue("@operations_subies", p.operations_subies ?? "");
        cmd.Parameters.AddWithValue("@suivi_traitement", p.suivi_traitement ?? "");

        await cmd.ExecuteNonQueryAsync();

        return Results.Ok($"Antécédents {id} mis à jour avec succès.");
    }

    public async Task<IResult> SoftDelete(int identifiant)
    {
        using var con = DbConnection.GetConnection();
        await con.OpenAsync();

        using var cmd = new NpgsqlCommand(
            "SELECT softdeletepatient(@identifiant)", con);

        cmd.Parameters.AddWithValue("identifiant", identifiant);
        var resultat = await cmd.ExecuteScalarAsync();

        if (resultat is bool succes && !succes)
        {
            return Results.NotFound($"Patient {identifiant} introuvable.");
        }

        return Results.Ok("Désactivation du dossier médical");
    }

    public async Task<int> TotalPatients()
    {
        using var con = DbConnection.GetConnection();
        await con.OpenAsync();

        using var cmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM T_PATIENT_PAT WHERE pat_etat = 'A'", con);
            var totalPatients =   Convert.ToInt32(await cmd.ExecuteScalarAsync());
          return totalPatients;
     }


    public async Task<int> TotalRDV()
    {
        using var con = DbConnection.GetConnection();
        await con.OpenAsync();

        using var cmd = new NpgsqlCommand("SELECT count(*) as totalRDV FROM t_rendez_vous_rdv where rdv_date = current_date", con);
        var totalRDV =   Convert.ToInt32(await cmd.ExecuteScalarAsync());
          return totalRDV;

    }


    public async Task<List<RDV>> ListeRDV()
    {
        var listRDV = new List<RDV>();

        await using var con = DbConnection.GetConnection();
        await con.OpenAsync();

        await using var cmd = new NpgsqlCommand(@"SELECT p.pat_prenom, p.pat_nom,r.rdv_date, r.rdv_heure, r.id_patient, r.rdv_etat, r.rdv_motif
               FROM t_rendez_vous_rdv r
                JOIN t_patient_pat as p on p.id_patient_pat = r.id_patient
                WHERE RDV_DATE = CURRENT_DATE
                ORDER BY rdv_heure ASC", con);

        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            listRDV.Add(new RDV
            {
                PrenomPatient = reader["pat_prenom"] == DBNull.Value ? "" : reader["pat_prenom"].ToString() ?? "",
                NomPatient = reader["pat_nom"] == DBNull.Value ? "" : reader["pat_nom"].ToString() ?? "",
                RDVdate = reader["rdv_date"] == DBNull.Value ? DateTime.MinValue : ((DateOnly)reader["rdv_date"]).ToDateTime(TimeOnly.MinValue),
                RDVheure = reader["rdv_heure"] == DBNull.Value ? TimeSpan.Zero : ((TimeOnly)reader["rdv_heure"]).ToTimeSpan(),
                idPatient = reader["id_patient"] == DBNull.Value ? 0 : Convert.ToInt32(reader["id_patient"]),
                RDVetat = reader["rdv_etat"] == DBNull.Value ? "" : reader["rdv_etat"].ToString() ?? "",
                RDVmotif = reader["rdv_motif"] == DBNull.Value ? "" : reader["rdv_motif"].ToString() ?? ""

            });
         }

        return listRDV;
    }

    public async Task<List<RDV>> RDVaVenir(String Username)
    {
        var listRDV = new List<RDV>();

        await using var con = DbConnection.GetConnection();
        await con.OpenAsync();

        await using var cmd = new NpgsqlCommand(@"SELECT m.pml_nom, p.pat_prenom, p.pat_nom,r.rdv_date, r.rdv_heure, r.id_patient, r.rdv_etat, r.rdv_motif
               FROM t_rendez_vous_rdv r
                JOIN t_patient_pat as p on p.id_patient_pat = r.id_patient
   				JOIN t_personnel_medical_pml as m on m.id_pml = r.id_pml
                WHERE m.pml_nom = @Username AND r.rdv_date > CURRENT_DATE
                ORDER BY r.rdv_heure ASC", con);

        cmd.Parameters.AddWithValue("Username", Username);

        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            listRDV.Add(new RDV
            {
                PrenomPatient = reader["pat_prenom"] == DBNull.Value ? "" : reader["pat_prenom"].ToString() ?? "",
                NomPatient = reader["pat_nom"] == DBNull.Value ? "" : reader["pat_nom"].ToString() ?? "",
                 NomMedecin = reader["pml_nom"] == DBNull.Value ? "" : reader["pml_nom"].ToString() ?? "",
                RDVdate = reader["rdv_date"] == DBNull.Value ? DateTime.MinValue : ((DateOnly)reader["rdv_date"]).ToDateTime(TimeOnly.MinValue),
                RDVheure = reader["rdv_heure"] == DBNull.Value ? TimeSpan.Zero : ((TimeOnly)reader["rdv_heure"]).ToTimeSpan(),
                idPatient = reader["id_patient"] == DBNull.Value ? 0 : Convert.ToInt32(reader["id_patient"]),
                RDVetat = reader["rdv_etat"] == DBNull.Value ? "" : reader["rdv_etat"].ToString() ?? "",
                RDVmotif = reader["rdv_motif"] == DBNull.Value ? "" : reader["rdv_motif"].ToString() ?? ""

            });
         }

        return listRDV;
    }
}