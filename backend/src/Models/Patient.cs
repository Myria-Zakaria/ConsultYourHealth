using System.Globalization;

public class Patient
{

    public int idPatient { get; set; }
    public int age {get;set;}
    public string nom { get; set; } = "";
    public string prenom { get; set; } = "";
public DateOnly? naissance { get; set; }
    public string sexe { get; set; } = "";
    public string numero { get; set; } = "";
    public string courriel { get; set; } = "";
    public string adresse { get; set; } = "";
    public string code_postale { get; set; } = "";
    public string ville { get; set; } = "";
    public string groupeSanguin { get; set; } = "";
    public string operations_subies { get; set; } = "";
    public string allergie_m { get; set; } = "";
    public string allergie_a { get; set; } = "";
    public string maladie_genetique { get; set; } = "";
    public string suivi_traitement { get; set; } = "";
    public string numeroDossier { get; set; } = "";


}