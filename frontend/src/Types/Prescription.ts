 export interface Prescription {
  identifiant?: number;
  titre: string| null ;
  details: string| null ;
  dosage : number | null ;
  duree : number| null ;
  pres_date : Date | null ;
}
