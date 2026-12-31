<script setup lang="ts">
import { onMounted, reactive, ref } from "vue";
import { useRouter } from "vue-router";

import type { Patient } from "@/Types/Patient";
import api from "../../../api/axios";

interface AntecedentsForm {
  operations_subies: string;
  allergie_a: string;
  allergie_m: string;
  suivi_traitement: string;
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
}>();

const router = useRouter();

const error = ref<string | null>(null);
const isSaving = ref(false);

const form = reactive<AntecedentsForm>({
  operations_subies: "",
  allergie_a: "",
  allergie_m: "",
  suivi_traitement: "",
});


 function isEmpty(value: unknown): boolean {
  return value === null || value === undefined || String(value).trim() === "";
}


function validateAntecedents(): boolean {
  if (
    isEmpty(form.operations_subies) ||
    isEmpty(form.allergie_a) ||
    isEmpty(form.allergie_m) ||
    isEmpty(form.suivi_traitement)
  ) {
    error.value =
      "Les antécédents médicaux du patient ne peuvent pas être vides.";
    return false;
  }

  error.value = null;
  return true;
}

function remplirFormulaire() {
  if (!props.patient) return;

  form.operations_subies = props.patient.operations_subies || "";
  form.allergie_a = props.patient.allergie_a || "";
  form.allergie_m = props.patient.allergie_m || "";
  form.suivi_traitement = props.patient.suivi_traitement || "";
}

async function save() {
  const token = localStorage.getItem("token");

  if (!token) {
    router.push("/seconnecter");
    return;
  }

  if (!validateAntecedents()) return;

  isSaving.value = true;
  error.value = null;

  try {
    const reponse = await api.put(
      `/modifierAntecedents/${props.patientId}`,
      {
        operations_subies: form.operations_subies,
        allergie_a: form.allergie_a,
        allergie_m: form.allergie_m,
        suivi_traitement: form.suivi_traitement,
      },
      {
        headers: {
          Authorization: `Bearer ${token}`,
        },
      },
    );

    if (!reponse.data) throw new Error(`Erreur: ${reponse.status}`);

    emit("saved", { ...props.patient, ...form } as Patient);
  } catch (erreur) {
    error.value = "Impossible de sauvegarder les antécédents médicaux";
    console.error(erreur);
  } finally {
    isSaving.value = false;
  }
}

onMounted(() => {
  if (props.mode === "edit") {
    remplirFormulaire();
  }
});
</script>

<template>
  <div v-if="mode === 'edit'" class="edit-form-card">
    <div v-if="error" class="error-banner">
      {{ error }}
    </div>

    <p class="sp-hint">Entrez "AUCUNE" si rien n'est à renseigner.</p>

    <div class="edit-field">
      <label>Opérations subies</label>
      <textarea v-model="form.operations_subies" rows="3"></textarea>
    </div>

    <div class="edit-field">
      <label>Allergies alimentaires</label>
      <textarea v-model="form.allergie_a" rows="3"></textarea>
    </div>

    <div class="edit-field">
      <label>Allergies médicamenteuses</label>
      <textarea v-model="form.allergie_m" rows="3"></textarea>
    </div>

    <div class="edit-field">
      <label>Traitements en cours</label>
      <textarea v-model="form.suivi_traitement" rows="3"></textarea>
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
        <span class="card-icon card-icon-medical">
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
            <path d="M9 2h6a1 1 0 0 1 1 1v2H8V3a1 1 0 0 1 1-1z" />
            <path
              d="M8 5H6a2 2 0 0 0-2 2v13a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V7a2 2 0 0 0-2-2h-2"
            />
            <line x1="12" y1="11" x2="12" y2="17" />
            <line x1="9" y1="14" x2="15" y2="14" />
          </svg>
        </span>

        <h3>Antécédents médicaux</h3>
      </div>

      <button @click="$emit('edit')">Modifier</button>
    </div>

    <div class="medical-list">
      <div>
        <span>Opérations</span>
        <p>{{ patient.operations_subies || "AUCUNE" }}</p>
      </div>

      <div>
        <span>Allergies alimentaires</span>
        <p>{{ patient.allergie_a || "AUCUNE" }}</p>
      </div>

      <div>
        <span>Allergies médicamenteuses</span>
        <p>{{ patient.allergie_m || "AUCUNE" }}</p>
      </div>

      <div>
        <span>Traitements</span>
        <p>{{ patient.suivi_traitement || "AUCUN" }}</p>
      </div>
    </div>
  </article>
</template>
