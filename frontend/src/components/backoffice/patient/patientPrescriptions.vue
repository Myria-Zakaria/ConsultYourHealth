<script setup lang="ts">
import { onMounted, reactive, ref } from "vue";
import { useRouter } from "vue-router";

import type { Prescription } from "@/Types/Prescription";
import api from "../../../api/axios";

const props = defineProps<{
  patientId: number;
  formVisible: boolean;
}>();

const emit = defineEmits<{
  (e: "loaded", prescriptions: Prescription[]): void;
  (e: "added"): void;
  (e: "cancel"): void;
}>();

const router = useRouter();


const prescriptions = ref<Prescription[]>([]);
const isSaving = ref(false);
const error = ref<string | null>(null);

const form = reactive({
  medicament: "",
  dosage: "",
  duree_valeur: "",
  instructions: "",
});



 function estNombre(value: unknown): boolean {
  return /^[0-9]+$/.test(String(value).trim());
}


async function getPrescriptions() {
  const token = localStorage.getItem("token");
  if (!token) return;

  try {
    const reponse = await api.get(
      `/listePrescriptionsPatient/${props.patientId}`,
      {
        headers: {
          Authorization: `Bearer ${token}`,
        },
      },
    );

    if (reponse.data) {
      prescriptions.value = await reponse.data;
      emit("loaded", prescriptions.value);
    }
  } catch (err) {
    console.error("Erreur chargement prescriptions", err);
  }
}

async function addPrescription() {
  const token = localStorage.getItem("token");

  if (!token) {
    router.push("/seconnecter");
    return;
  }

  error.value = null;

  const medicament = form.medicament.trim();
  const dosage = String(form.dosage).trim();
  const duree = String(form.duree_valeur).trim();
  const instructions = form.instructions.trim();

  if (!medicament || !dosage || !duree) {
    error.value = "Veuillez remplir tous les champs obligatoires";
    return;
  }

  if (!estNombre(dosage)) {
    error.value = "Le dosage ne doit contenir que des chiffres.";
    return;
  }

  if (!estNombre(duree)) {
    error.value = "La durée ne doit contenir que des chiffres.";
    return;
  }

  isSaving.value = true;

  try {
    const reponse = await api.post(`/ajouterPrescription/${props.patientId}`,
    {
         titre: medicament,
        details: instructions,
        dosage: Number(dosage),
        duree: Number(duree),
      },
       {  headers: {
         Authorization: `Bearer ${token}`,
      },
    });

    if (!reponse.data) throw new Error(`Erreur: ${reponse.status}`);

    form.medicament = "";
    form.dosage = "";
    form.duree_valeur = "";
    form.instructions = "";
    error.value = null;

    await getPrescriptions();
    emit("added");
  } catch (erreur) {
    error.value = "Impossible d'ajouter la prescription";
    console.error(erreur);
  } finally {
    isSaving.value = false;
  }
}

function cancel() {
  form.medicament = "";
  form.dosage = "";
  form.duree_valeur = "";
  form.instructions = "";
  error.value = null;
  emit("cancel");
}

function formatDate(d: Date | string | null | undefined): string {
  if (!d) return "—";

  try {
    return new Date(d).toLocaleDateString("fr-FR", {
      day: "numeric",
      month: "long",
      year: "numeric",
    });
  } catch {
    return String(d);
  }
}

function formatDuree(days: number | null): string {
  if (!days) return "";
  return `${days} jour${days > 1 ? "s" : ""}`;
}


onMounted(() => {
  getPrescriptions();
});
</script>

<template>
  <div>
    <div v-if="formVisible" class="sp-add-form">
      <div v-if="error" class="error-banner">
        {{ error }}
      </div>

      <div class="edit-field">

        <label>Médicament *</label>

        <input
          v-model="form.medicament"
          type="text"
          placeholder="Nom du médicament"
        />
      </div>

      <div class="sp-row">
        <div class="edit-field">
          <label>Dosage (mg) *</label>

          <input v-model="form.dosage" type="text" placeholder="ex : 500" />
        </div>

        <div class="edit-field">
          <label>Durée (jours) *</label>

          <input
            v-model="form.duree_valeur"
            type="text"
            placeholder="ex : 7"
          />
        </div>
      </div>

      <div class="edit-field">
        <label>Instructions</label>

        <textarea
          v-model="form.instructions"
          rows="3"
          placeholder="Posologie, remarques..."
        ></textarea>
      </div>

      <div class="sp-form-actions">
        <button
          class="sp-btn-primary"
          @click="addPrescription"
          :disabled="isSaving"
        >
          {{ isSaving ? "Ajout..." : "Ajouter" }}
        </button>

        <button class="sp-btn-cancel" @click="cancel">Annuler</button>
      </div>
    </div>

    <div v-if="prescriptions.length > 0" class="sp-items-list">
      <div v-for="(presc, i) in prescriptions" :key="i" class="rx-item">
        <div class="rx-top-row">
          <div class="rx-drug-name">
            <span class="rx-label">médicament  {{ presc.titre }}</span>
          </div>

          <span class="rx-code">{{ formatDate(presc.pres_date) }}</span>
        </div>

        <div v-if="presc.details" class="rx-note">
          <span class="rx-label">instructions</span>
          {{ presc.details }}
        </div>

        <div class="rx-data-grid" v-if="presc.dosage || presc.duree">
          <div class="rx-data-row" v-if="presc.dosage">
            <span class="rx-label">dosage</span>
            <span class="rx-value">{{ presc.dosage }} <span class="rx-unit">mg</span></span>
          </div>

          <div class="rx-data-row" v-if="presc.duree">
            <span class="rx-label">durée</span>
            <span class="rx-value">{{ formatDuree(presc.duree) }}</span>
          </div>
        </div>
      </div>
    </div>

    <div v-else-if="!formVisible" class="empty-state">
      Aucune prescription. Appuyez sur + pour en ajouter une.
    </div>
  </div>
</template>
