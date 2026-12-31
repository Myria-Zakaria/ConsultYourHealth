using Npgsql;

public class VisiteurInfos
{
    public async Task<List<Specialistes>> getSpecialites()
    {
        using var con = DbConnection.GetConnection();
        await con.OpenAsync();

        var listeSpecialistes = new List<Specialistes>();

        using var cmd = new NpgsqlCommand(
            @"SELECT id_pml, pml_nom, pml_prenom, pml_presentation, spe_specialisation
              FROM t_personnel_medical_pml p
              JOIN t_specialisation_spe s ON s.id_spe = p.id_spe_pml
              WHERE s.spe_role_spe NOT IN ('I', 'A')
              LIMIT 20", con);

        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            listeSpecialistes.Add(new Specialistes
            {
                idSpecialistes = reader["id_pml"] == DBNull.Value ? 0 : Convert.ToInt32(reader["id_pml"]),

                nom = reader["pml_nom"] == DBNull.Value ? "" : reader["pml_nom"].ToString()!,
                prenom = reader["pml_prenom"] == DBNull.Value ? "" : reader["pml_prenom"].ToString()!,
                presentation = reader["pml_presentation"] == DBNull.Value ? "" : reader["pml_presentation"].ToString()!,
                specialisation = reader["spe_specialisation"] == DBNull.Value ? "" : reader["spe_specialisation"].ToString()!,
            });
        }

        return listeSpecialistes;
    }
}