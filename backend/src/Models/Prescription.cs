using System.Globalization;
public class Prescription
{
  public int identifiant { get; set; }
  public string titre { get; set; } = "";
  public string details { get; set; } = "";
  public int dosage { get; set; }
  public int duree { get; set; }
   public DateTime? pres_date { get; set; }
}