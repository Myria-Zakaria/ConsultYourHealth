using Npgsql;

public class PrescriptionRepository
{
    public async Task<IResult> AddPrescriptions(int idPatient, Prescription p)
    {
        using var con = DbConnection.GetConnection();
        con.Open();

        using var cmd = new NpgsqlCommand(@"
            INSERT INTO t_prescription_pre
            (id_patient_pre, pre_titre, pre_detail, pre_date, pre_etat, pre_duree, pre_dosage)
            VALUES (@id, @t, @d, CURRENT_TIMESTAMP, 'A', @dur, @dos)", con);

        cmd.Parameters.AddWithValue("@id",  idPatient);
        cmd.Parameters.AddWithValue("@t",   p.titre);
        cmd.Parameters.AddWithValue("@d",   p.details);
        cmd.Parameters.AddWithValue("@dos", p.dosage);
         cmd.Parameters.AddWithValue("@dur", p.duree == 0 ? DBNull.Value : (object)p.duree);

        cmd.ExecuteNonQuery();
        return Results.Ok();
    }

    public async Task<List<Prescription>> PatientsPrescriptionsActives(int idPatient)
    {
        var presActives = new List<Prescription>();
        using var con = DbConnection.GetConnection();
        con.Open();
        using var cmd = new NpgsqlCommand(@"
            SELECT * FROM t_prescription_pre e
            LEFT JOIN t_personnel_medical_pml p ON p.id_pml = e.id_pml_pre
            WHERE pre_etat = 'A' AND id_patient_pre = @idPatient", con);
        cmd.Parameters.AddWithValue("@idPatient", idPatient);
        var reader = cmd.ExecuteReader();
        while (await reader.ReadAsync())
        {
           presActives.Add(new Prescription
            {
                titre     = reader["pre_titre"]  == DBNull.Value ? "" : reader["pre_titre"].ToString()!,
                details   = reader["pre_detail"] == DBNull.Value ? "" : reader["pre_detail"].ToString()!,
                pres_date = reader["pre_date"] as DateTime?,
                duree     = reader["pre_duree"]  == DBNull.Value ? 0 : Convert.ToInt32(reader["pre_duree"]),
                dosage    = reader["pre_dosage"]  == DBNull.Value ? 0 : Convert.ToInt32(reader["pre_dosage"]),
            });
        }
        return presActives;
    }
}