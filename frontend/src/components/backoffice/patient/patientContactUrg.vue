<script setup lang="ts">
import { onMounted, reactive, ref } from "vue";
import { useRouter } from "vue-router";

import type { ContactUrgence } from "@/Types/ContactUrgence";
import api from "../../../api/axios";

interface ContactForm {
  contact_nom: string;
  contact_prenom: string;
  contact_telephone: string;
  contact_courriel: string;
}

const props = withDefaults(
  defineProps<{
    mode?: "view" | "edit";
    patientId: number;
    contact?: ContactUrgence | null;
  }>(),
  {
    mode: "view",
  },
);

const emit = defineEmits<{
  (e: "edit"): void;
  (e: "saved", contact: ContactUrgence): void;
  (e: "cancel"): void;
}>();

const router = useRouter();

const error = ref<string | null>(null);
const isSaving = ref(false);

const form = reactive<ContactForm>({
  contact_nom: "",
  contact_prenom: "",
  contact_telephone: "",
  contact_courriel: "",
});

function remplirFormulaire() {
  if (!props.contact) return;

  form.contact_nom = props.contact.nom || "";
  form.contact_prenom = props.contact.prenom || "";
  form.contact_telephone = props.contact.numero || "";
  form.contact_courriel = props.contact.courriel || "";
}

async function save() {
  const token = localStorage.getItem("token");

  if (!token) {
    router.push("/seconnecter");
    return;
  }

  isSaving.value = true;
  error.value = null;

  try {
    const reponse = await api.put(
      `/modifierContactUrgence/${props.patientId}`,
      {
        nom: form.contact_nom,
        prenom: form.contact_prenom,
        numero: form.contact_telephone,
        courriel: form.contact_courriel,
      },
      {
        headers: {
          Authorization: `Bearer ${token}`,
        },
      },
    );

    if (!reponse.data) throw new Error(`Erreur: ${reponse.status}`);

    emit("saved", {
      ...props.contact,
      nom: form.contact_nom,
      prenom: form.contact_prenom,
      numero: form.contact_telephone,
      courriel: form.contact_courriel,
    } as ContactUrgence);
  } catch (erreur) {
    error.value = "Impossible de sauvegarder le contact d'urgence";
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

    <div class="edit-field">
      <label>Nom</label>
      <input v-model="form.contact_nom" type="text" />
    </div>

    <div class="edit-field">
      <label>Prénom</label>
      <input v-model="form.contact_prenom" type="text" />
    </div>

    <div class="edit-field">
      <label>Téléphone</label>
      <input v-model="form.contact_telephone" type="tel" />
    </div>

    <div class="edit-field">
      <label>Email</label>
      <input v-model="form.contact_courriel" type="email" />
    </div>

    <div class="sp-form-actions">
      <button class="sp-btn-primary" @click="save" :disabled="isSaving">
        {{ isSaving ? "Sauvegarde..." : "Sauvegarder" }}
      </button>

      <button class="sp-btn-cancel" @click="$emit('cancel')">Annuler</button>
    </div>
  </div>

  <article v-else class="info-card">
    <div class="card-header">
      <div class="card-title-group">
        <span class="card-icon card-icon-contact">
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
            <path
              d="M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72c.127.96.362 1.903.7 2.81a2 2 0 0 1-.45 2.11L8.09 9.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45c.907.338 1.85.573 2.81.7A2 2 0 0 1 22 16.92z"
            />
          </svg>
        </span>

        <h3>Contact d'urgence</h3>
      </div>

      <button @click="$emit('edit')">Modifier</button>
    </div>

    <div v-if="contact" class="card-grid-2">
      <div class="info-row">
        <span>Nom</span>
        <strong>{{ contact.nom || "Non renseigné" }}</strong>
      </div>

      <div class="info-row">
        <span>Prénom</span>
        <strong>{{ contact.prenom || "Non renseigné" }}</strong>
      </div>

      <div class="info-row">
        <span>Téléphone</span>
        <strong>{{ contact.numero || "Non renseigné" }}</strong>
      </div>

      <div class="info-row">
        <span>Email</span>
        <strong>{{ contact.courriel || "Non renseigné" }}</strong>
      </div>
    </div>

    <p v-else class="empty-text">Aucun contact d'urgence renseigné.</p>
  </article>
</template>
