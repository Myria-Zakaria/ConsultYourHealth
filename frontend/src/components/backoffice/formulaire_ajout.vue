<script setup lang="ts">
import { ref } from "vue";
import type { Patient } from "@/Types/Patient.ts";
import type { ContactUrgence } from "@/Types/ContactUrgence.ts";
import router from "../../router/router.ts";
import api from "../../api/axios.ts";

const submitted = ref(false);
const notes = ref("");
const errorMessage = ref("");
const isSaving = ref(false);

const newPatient = ref<Patient>({
  idPatient: 0,
  age: 0,
  nom: "",
  prenom: "",
  naissance: null,
  sexe: "",
  numero: null,
  courriel: "",
  adresse: null,
  code_postale: "",
  ville: "",
  groupeSanguin: null,
  operations_subies: null,
  maladie_genetique: null,
  allergie_m: null,
  allergie_a: null,
  suivi_traitement: null,
  numeroDossier: "",
});

const contact = ref<ContactUrgence>({
  nom: "",
  prenom: "",
  numero: "",
  courriel: "",
  adresse: "",
});

function isEmpty(value: unknown): boolean {
  return value === null || value === undefined || String(value).trim() === "";
}

function contientUniquementDesLettres(texte: string): boolean {
  return /^[A-Za-zÀ-ÖØ-öø-ÿ' -]+$/.test(texte.trim());
}

function contientUniquementDesChiffres(value: unknown): boolean {
  return /^[0-9]{8,15}$/.test(String(value).trim());
}

function validateForm(): boolean {
  const p = newPatient.value;
  const c = contact.value;

  if (
    isEmpty(p.nom) ||
    isEmpty(p.prenom) ||
    isEmpty(p.naissance) ||
    isEmpty(p.sexe) ||
    isEmpty(p.numero) ||
    isEmpty(p.courriel) ||
    isEmpty(p.adresse) ||
    isEmpty(p.code_postale) ||
    isEmpty(p.ville) ||
    isEmpty(p.groupeSanguin) ||
    isEmpty(p.operations_subies) ||
    isEmpty(p.allergie_a) ||
    isEmpty(p.allergie_m) ||
    isEmpty(p.suivi_traitement) ||
    isEmpty(p.maladie_genetique)
  ) {
    errorMessage.value =
      "Veuillez remplir tous les champs obligatoires des informations personnelles et des antécédents médicaux du patient.";
    return false;
  }

  if (!contientUniquementDesLettres(p.nom)) {
    errorMessage.value = "Le nom du patient ne doit contenir que des lettres.";
    return false;
  }

  if (!contientUniquementDesLettres(p.prenom)) {
    errorMessage.value =
      "Le prénom du patient ne doit contenir que des lettres.";
    return false;
  }

  if (!contientUniquementDesChiffres(p.numero)) {
    errorMessage.value = "Le numéro de téléphone du patient est invalide.";
    return false;
  }

  if (!isEmpty(c.nom) && !contientUniquementDesLettres(c.nom)) {
    errorMessage.value = "Le nom du contact ne doit contenir que des lettres.";
    return false;
  }

  if (!isEmpty(c.prenom) && !contientUniquementDesLettres(c.prenom)) {
    errorMessage.value =
      "Le prénom du contact ne doit contenir que des lettres.";
    return false;
  }

  if (!isEmpty(c.numero) && !contientUniquementDesChiffres(c.numero)) {
    errorMessage.value = "Le numéro de téléphone du contact est invalide.";
    return false;
  }

  errorMessage.value = "";
  return true;
}

function back() {
  router.push("/app/GestionPatient");
}

async function addPatient(p: Patient, c: ContactUrgence) {
  if (!validateForm()) return;

  if (isSaving.value) return;

  isSaving.value = true;

  try {
    await api.post("/ajouterPatient", {
      newPatient: {
        nom: p.nom,
        prenom: p.prenom,
        sexe: p.sexe,
        numero: p.numero,
        naissance: p.naissance,
        courriel: p.courriel,
        adresse: p.adresse,
        code_postale: p.code_postale,
        ville: p.ville,
        groupeSanguin: p.groupeSanguin,
        operations_subies: p.operations_subies,
        allergie_m: p.allergie_m,
        allergie_a: p.allergie_a,
        maladie_genetique: p.maladie_genetique,
        suivi_traitement: p.suivi_traitement,
        notes: notes.value,
      },
      newContact: {
        nom: c.nom,
        prenom: c.prenom,
        numero: c.numero,
        courriel: c.courriel,
        adresse: c.adresse,
      },
    });

    submitted.value = true;

  } catch (erreur) {
    errorMessage.value =
      "Une erreur est survenue lors de l'ajout du patient.";
    console.error("Erreur :", erreur);
  } finally {
    isSaving.value = false;
  }
}

function reset() {
  newPatient.value = {
    idPatient: 0,
    age: 0,
    nom: "",
    prenom: "",
    naissance: null,
    sexe: "",
    numero: null,
    courriel: "",
    adresse: null,
    code_postale: "",
    ville: "",
    groupeSanguin: null,
    operations_subies: null,
    maladie_genetique: null,
    allergie_m: null,
    allergie_a: null,
    suivi_traitement: null,
    numeroDossier: "",
  };

  contact.value = {
    nom: "",
    prenom: "",
    numero: "",
    courriel: "",
    adresse: "",
  };

  notes.value = "";
  errorMessage.value = "";
  submitted.value = false;
}

</script>

<template>
  <div class="page">
    <div v-if="submitted" class="success-panel">
      <div class="success-icon">✓</div>
      <h2>Patient ajouté avec succès</h2>
      <p>Le dossier médical a été créé et enregistré.</p>

      <div class="success-actions">
        <button class="btn primary" @click="reset">+ Nouveau patient</button>
        <button class="btn" @click="back">Voir la liste des patients</button>
      </div>
    </div>

    <form
      v-else
      class="form-page"
      @submit.prevent="addPatient(newPatient, contact)"
    >
      <p v-if="errorMessage" class="error-message">
        {{ errorMessage }}
      </p>

      <!-- BLOC 1 - INFORMATIONS PERSONNELLES -->
      <section class="card">
        <h2>Informations personnelles</h2>

        <div class="grid two">
          <div class="field">
            <label for="nom">Nom</label>
            <input
              id="nom"
              v-model="newPatient.nom"
              type="text"
              placeholder="Dupont"
            />
          </div>

          <div class="field">
            <label for="prenom">Prénom</label>
            <input
              id="prenom"
              v-model="newPatient.prenom"
              type="text"
              placeholder="Marie"
            />
          </div>

          <div class="field">
            <label for="naissance">Date naissance</label>
            <input
              id="naissance"
              v-model="newPatient.naissance"
              type="date"
            />
          </div>

          <div class="field">
            <label for="sexe">Sexe</label>
            <select id="sexe" v-model="newPatient.sexe">
              <option value="">—</option>
              <option value="F">Féminin</option>
              <option value="M">Masculin</option>
            </select>
          </div>

          <div class="field">
            <label for="telephone">Téléphone</label>
            <input
              id="telephone"
              v-model="newPatient.numero"
              type="tel"
            />
          </div>

          <div class="field">
            <label for="email">Email</label>
            <input
              id="email"
              v-model="newPatient.courriel"
              type="email"
            />
          </div>

          <div class="field">
            <label for="adresse">Adresse</label>
            <input
              id="adresse"
              v-model="newPatient.adresse"
              type="text"
            />
          </div>

          <div class="field">
            <label for="code_postale">Code postal</label>
            <input
              id="code_postale"
              v-model="newPatient.code_postale"
              type="text"
            />
          </div>

          <div class="field">
            <label for="ville">Ville</label>
            <input
              id="ville"
              v-model="newPatient.ville"
              type="text"
            />
          </div>

          <div class="field">
            <label for="groupeSanguin">Groupe sanguin</label>
            <select id="groupeSanguin" v-model="newPatient.groupeSanguin">
              <option value="">—</option>
              <option>A+</option>
              <option>A−</option>
              <option>B+</option>
              <option>B−</option>
              <option>O+</option>
              <option>O−</option>
            </select>
          </div>
        </div>
      </section>

      <!-- BLOC 2 - ANTÉCÉDENTS MÉDICAUX -->
      <section class="card">
        <h2>Antécédents médicaux</h2>

        <div class="grid two">
          <div class="field">
            <label for="operations">Opérations</label>
            <input
              id="operations"
              v-model="newPatient.operations_subies"
              type="text"
            />
          </div>

          <div class="field">
            <label for="allergie_a">Allergies alimentaires</label>
            <input
              id="allergie_a"
              v-model="newPatient.allergie_a"
              type="text"
            />
          </div>

          <div class="field">
            <label for="allergie_m">Allergies médicament</label>
            <input
              id="allergie_m"
              v-model="newPatient.allergie_m"
              type="text"
            />
          </div>

          <div class="field">
            <label for="suivi_traitement">Traitement en cours</label>
            <input
              id="suivi_traitement"
              v-model="newPatient.suivi_traitement"
              type="text"
            />
          </div>

          <div class="field">
            <label for="maladie_genetique">Antécédents familiaux</label>
            <input
              id="maladie_genetique"
              v-model="newPatient.maladie_genetique"
              type="text"
            />
          </div>

          <div class="field">
            <label for="documents">Documents</label>
            <input id="documents" type="file" />
          </div>
        </div>
      </section>

      <!-- BLOC 3 - CONTACT URGENCE -->
      <section class="card">
        <h2>Contact urgence</h2>

        <div class="grid two">
          <div class="field">
            <label for="contact_nom">Nom</label>
            <input
              id="contact_nom"
              v-model="contact.nom"
              type="text"
            />
          </div>

          <div class="field">
            <label for="contact_prenom">Prénom</label>
            <input
              id="contact_prenom"
              v-model="contact.prenom"
              type="text"
            />
          </div>

          <div class="field">
            <label for="contact_telephone">Téléphone</label>
            <input
              id="contact_telephone"
              v-model="contact.numero"
              type="tel"
            />
          </div>

          <div class="field">
            <label for="contact_email">Email</label>
            <input
              id="contact_email"
              v-model="contact.courriel"
              type="email"
            />
          </div>

          <div class="field full">
            <label for="contact_adresse">Adresse</label>
            <input
              id="contact_adresse"
              v-model="contact.adresse"
              type="text"
            />
          </div>
        </div>
      </section>

      <!-- BLOC 4 - NOTES -->
      <section class="card">
        <h2>Notes médicales</h2>

        <div class="field">
          <textarea
            v-model="notes"
            placeholder="Observations, contexte, demandes particulières..."
          ></textarea>
        </div>
      </section>

      <!-- BOUTONS EN BAS À DROITE -->
      <div class="bottom-actions">
        <div class="buttons">
          <button class="btn" type="button" @click="reset">Annuler</button>
          <button class="btn primary" type="submit" :disabled="isSaving">✓ Valider</button>
        </div>
      </div>
    </form>
  </div>
</template>
