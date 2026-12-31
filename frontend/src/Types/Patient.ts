

export interface Patient {
  idPatient: number
  age : number
  nom: string
  prenom: string
  naissance: Date | null
  sexe: string
  numero: string | null
  courriel: string
  adresse: string | null
  code_postale: string
  ville: string
  groupeSanguin: string | null
  operations_subies: string | null
  maladie_genetique: string | null
  allergie_m: string | null
  allergie_a: string | null
  suivi_traitement: string | null
  numeroDossier: string
}
