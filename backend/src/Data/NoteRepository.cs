using Npgsql;

public class NoteRepository
{
    public async Task<IResult> AddNote(int idPatient, Note note)
    {
        using var con = DbConnection.GetConnection();
        con.Open();

        using var cmd = new NpgsqlCommand(@"
            INSERT INTO T_NOTE_NTE
            (nte_titre, nte_date, nte_contenu, id_patient_nte)
            VALUES (@t, CURRENT_TIMESTAMP, @c, @p)", con);

        cmd.Parameters.AddWithValue("@t", note.titre);
        cmd.Parameters.AddWithValue("@c", note.contenu);
        cmd.Parameters.AddWithValue("@p", idPatient);
        await cmd.ExecuteNonQueryAsync();
         return Results.Ok();
    }

    public async Task<List<Note>> GetNotes(int idPatient)
    {
        var list = new List<Note>();

        using var con = DbConnection.GetConnection();
        con.Open();

        using var cmd = new NpgsqlCommand("SELECT * FROM t_note_nte WHERE id_patient_nte=@id", con);

        cmd.Parameters.AddWithValue("@id", idPatient);

        using var reader = cmd.ExecuteReader();

        while (await reader.ReadAsync())
        {
            list.Add(new Note
            {
                idPatient = reader["id_patient_nte"] == DBNull.Value ? 0 : Convert.ToInt32(reader["id_patient_nte"]),
                titre = reader["nte_titre"] == DBNull.Value ? "" : reader["nte_titre"].ToString()!,
                contenu = reader["nte_contenu"] == DBNull.Value ? "" : reader["nte_contenu"].ToString()!,
                date = reader["nte_date"] == DBNull.Value ? "" : reader["nte_date"].ToString()!,
            });
         }

        return list;
    }
}