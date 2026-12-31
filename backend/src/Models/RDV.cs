using System.Globalization;

public class RDV
{

    public string PrenomPatient { get; set; } = "";
    public string NomPatient { get; set; } = "";
    public DateTime RDVdate { get; set; }
    public TimeSpan RDVheure { get; set; }
    public int idPatient { get; set; }
    public string RDVetat { get; set; } = "";
    public string RDVmotif { get; set; } = "";
    public string NomMedecin { get;  set; }= "";
}
