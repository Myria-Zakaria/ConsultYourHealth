<script setup lang="ts">
import { onMounted, reactive, ref } from "vue";
import { useRouter } from "vue-router";

import type { Patient } from "@/Types/Patient";
import type { ContactUrgence } from "@/Types/ContactUrgence";
import api from "../../../api/axios";

interface InfosForm {
  nom: string;
  prenom: string;
  naissance: string;
  sexe: string;
  numero: string;
  courriel: string;
  adresse: string;
  groupeSanguin: string;
}

const props = withDefaults(
  defineProps<{
    mode?: "view" | "edit";
    patientId: number;
    patient?: Patient | null;
  }>(),
  {
    mode: "view",
  },
);

const emit = defineEmits<{
  (e: "edit"): void;
  (e: "saved", patient: Patient): void;
  (e: "cancel"): void;
  (e: "loaded", patient: Patient, contact: ContactUrgence | null): void;
}>();

const router = useRouter();

const patient = ref<Patient | null>(props.patient ?? null);
const isLoading = ref(true);
const error = ref<string | null>(null);
const isSaving = ref(false);

const form = reactive<InfosForm>({
  nom: "",
  prenom: "",
  naissance: "",
  sexe: "",
  numero: "",
  courriel: "",
  adresse: "",
  groupeSanguin: "",
});


 function isEmpty(value: unknown): boolean {
  return value === null || value === undefined || String(value).trim() === "";
}

 function contientUniquementDesLettres(texte: string): boolean {
  return /^[A-Za-zÀ-ÖØ-öø-ÿ' -]+$/.test(texte.trim());
}

 function contientUniquementDesChiffres(value: unknown): boolean {
  return /^[0-9+\s]{8,15}$/.test(String(value).trim());
}


function validateInfosPersonnelles(): boolean {
  if (
    isEmpty(form.nom) ||
    isEmpty(form.prenom) ||
    isEmpty(form.naissance) ||
    isEmpty(form.sexe) ||
    isEmpty(form.numero) ||
    isEmpty(form.courriel) ||
    isEmpty(form.adresse) ||
    isEmpty(form.groupeSanguin)
  ) {
    error.value =
      "Les informations personnelles du patient ne peuvent pas être vides.";
    return false;
  }

  if (!contientUniquementDesLettres(form.nom)) {
    error.value = "Le nom du patient ne doit contenir que des lettres.";
    return false;
  }

  if (!contientUniquementDesLettres(form.prenom)) {
    error.value = "Le prénom du patient ne doit contenir que des lettres.";
    return false;
  }

  if (!contientUniquementDesChiffres(form.numero)) {
    error.value = "Le téléphone ne doit contenir que des chiffres.";
    return false;
  }

  error.value = null;
  return true;
}

async function getPatientDetails() {
  const token = localStorage.getItem("token");

  if (!token) {
    router.push("/seconnecter");
    return;
  }

  isLoading.value = true;
  error.value = null;

  try {
    const reponse = await api.get(`/infosPatient/${props.patientId}`, {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    if (reponse.status === 401) {
      localStorage.removeItem("token");
      router.push("/seconnecter");
      return;
    }

    if (!reponse.data) throw new Error(`Erreur ${reponse.status}`);

    const resultat = await reponse.data;

    patient.value = resultat.patient;
    emit("loaded", resultat.patient, resultat.contact ?? null);
  } catch (err) {
    error.value = "Impossible de charger les informations du patient";
    console.error(err);
  } finally {
    isLoading.value = false;
  }
}

function remplirFormulaire() {
  if (!props.patient) return;

  form.nom = props.patient.nom || "";
  form.prenom = props.patient.prenom || "";
  form.naissance = props.patient.naissance
    ? String(props.patient.naissance).split("T")[0]
    : "";
  form.sexe = props.patient.sexe || "";
  form.numero = props.patient.numero || "";
  form.courriel = props.patient.courriel || "";
  form.adresse = props.patient.adresse || "";
  form.groupeSanguin = props.patient.groupeSanguin || "";
}

async function save() {
  const token = localStorage.getItem("token");

  if (!token) {
    router.push("/seconnecter");
    return;
  }

  if (!validateInfosPersonnelles()) return;

  isSaving.value = true;
  error.value = null;

  try {
    const reponse = await api.put(
      `/modifierInfosPatient/${props.patientId}`,
      {
        nom: form.nom,
        prenom: form.prenom,
        naissance: form.naissance,
        sexe: form.sexe,
        numero: form.numero,
        courriel: form.courriel,
        adresse: form.adresse,
        groupeSanguin: form.groupeSanguin,
      },
      {
        headers: {
          Authorization: `Bearer ${token}`,
        },
      },
    );

    if (!reponse.data) throw new Error(`Erreur: ${reponse.status}`);

    emit("saved", {
      ...props.patient,
      ...form,
      naissance: form.naissance ? new Date(form.naissance) : null,
    } as Patient);
  } catch (erreur) {
    error.value = "Impossible de sauvegarder les informations personnelles";
    console.error(erreur);
  } finally {
    isSaving.value = false;
  }
}

onMounted(() => {
  if (props.mode === "edit") {
    remplirFormulaire();
  } else {
    getPatientDetails();
  }
});
</script>

<template>
  <div v-if="mode === 'edit'" class="edit-form-card">
    <div v-if="error" class="error-banner">
      {{ error }}
    </div>

    <div class="edit-field">
      <label>Nom</label>
      <input v-model="form.nom" type="text" />
    </div>

    <div class="edit-field">
      <label>Prénom</label>
      <input v-model="form.prenom" type="text" />
    </div>

    <div class="edit-field">
      <label>Date de naissance</label>
      <input v-model="form.naissance" type="date" />
    </div>

    <div class="edit-field">
      <label>Sexe</label>
      <select v-model="form.sexe">
        <option value="">-</option>
        <option value="M">Masculin</option>
        <option value="F">Féminin</option>
      </select>
    </div>

    <div class="edit-field">
      <label>Téléphone</label>
      <input v-model="form.numero" type="tel" />
    </div>

    <div class="edit-field">
      <label>Email</label>
      <input v-model="form.courriel" type="email" />
    </div>

    <div class="edit-field">
      <label>Adresse</label>
      <input v-model="form.adresse" type="text" />
    </div>

    <div class="edit-field">
      <label>Groupe sanguin</label>
      <input v-model="form.groupeSanguin" type="text" />
    </div>

    <div class="sp-form-actions">
      <button class="sp-btn-primary" @click="save" :disabled="isSaving">
        {{ isSaving ? "Sauvegarde..." : "Sauvegarder" }}
      </button>

      <button class="sp-btn-cancel" @click="$emit('cancel')">Annuler</button>
    </div>
  </div>

  <article v-else-if="patient" class="info-card">
    <div class="card-header">
      <div class="card-title-group">
        <span class="card-icon card-icon-perso">
          <svg
            width="20"
            height="20"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            stroke-width="2.2"
            stroke-linecap="round"
            stroke-linejoin="round"
          >
            <circle cx="12" cy="8" r="4" />
            <path d="M4 21c0-4.4 3.6-8 8-8s8 3.6 8 8" />
          </svg>
        </span>

        <h3>Informations personnelles</h3>
      </div>

      <button @click="$emit('edit')">Modifier</button>
    </div>

    <div class="card-grid-2">
      <div class="info-row">
        <span>Âge</span>
        <strong>{{ patient.age || "Non renseigné" }}</strong>
      </div>

      <div class="info-row">
        <span>Groupe sanguin</span>
        <strong>{{ patient.groupeSanguin || "Non renseigné" }}</strong>
      </div>

      <div class="info-row">
        <span>Téléphone</span>
        <strong>{{ patient.numero || "Non renseigné" }}</strong>
      </div>

      <div class="info-row">
        <span>Email</span>
        <strong>{{ patient.courriel || "Non renseigné" }}</strong>
      </div>
    </div>
  </article>
</template>
