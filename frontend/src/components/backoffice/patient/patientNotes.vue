<script setup lang="ts">
import { onMounted, reactive, ref } from "vue";
import { useRouter } from "vue-router";

import type { Note } from "@/Types/Note";
import api from "../../../api/axios";
import { useUserStore } from "../../../stores/useUserStore";
import { storeToRefs } from "pinia";

const props = defineProps<{
  patientId: number;
  formVisible: boolean;
}>();

const emit = defineEmits<{
  (e: "loaded", notes: Note[]): void;
  (e: "added"): void;
  (e: "cancel"): void;
}>();

const router = useRouter();

const authStore = useUserStore();
const { user } = storeToRefs(authStore);

const notes = ref<Note[]>([]);
const isSaving = ref(false);
const error = ref<string | null>(null);

const form = reactive({
  titre: "",
  contenu: "",
  idPatient: props.patientId,
});

async function getNotes() {
  const token = localStorage.getItem("token");
  if (!token) return;

  try {
    const reponse = await api.get(`listeNotesPatient/${props.patientId}`, {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    if (reponse.data) {
      notes.value = await reponse.data;
       emit("loaded", notes.value);
    }
  } catch (err) {
    console.error("Erreur chargement notes", err);
  }
}

async function addNote() {
  const token = localStorage.getItem("token");

  if (!token) {
    router.push("/seconnecter");
    return;
  }

  if (!form.contenu.trim()) {
    error.value = "Veuillez saisir le contenu de la note";
    return;
  }

  isSaving.value = true;
  error.value = null;

  try {
    const reponse = await api.post(`/ajouterNote/${props.patientId}`,
    {
         titre: form.titre,
        contenu: form.contenu,
        idPatient: form.idPatient,
      },
      { headers: {
         Authorization: `Bearer ${token}`,
      },
    });

     if (!reponse.data) throw new Error(`Erreur: ${reponse.status}`);

    form.contenu = "";
    form.titre = "";
    form.idPatient = props.patientId;
    error.value = null;

     await getNotes();
    emit("added");
  } catch (erreur) {
    error.value = "Impossible d'ajouter la note";
    console.error(erreur);
  } finally {
    isSaving.value = false;
  }
}

function cancel() {
  form.contenu = "";
  form.titre = "";
  error.value = null;
  emit("cancel");
}

function formatDate(d: Date | string | null | undefined): string {
  if (!d) return "";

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

onMounted(() => {
  getNotes();
});
</script>

<template>
  <div>
    <div v-if="formVisible" class="sp-add-form">
      <div v-if="error" class="error-banner">
        {{ error }}
      </div>

      <div class="edit-field">
        <label>Titre de la note</label>

        <input
          v-model="form.titre"
          type="text"
          placeholder="Titre de la note..."
        />
        {{ form.titre }}
      </div>

      <div class="edit-field">
        <label>Contenu de la note</label>

        <textarea
          v-model="form.contenu"
          rows="5"
          placeholder="Saisir la note..."
        ></textarea>
      </div>

      <div class="sp-form-actions">
        <button class="sp-btn-primary" @click="addNote" :disabled="isSaving">
          {{ isSaving ? "Ajout..." : "Ajouter la note" }}
        </button>

        <button class="sp-btn-cancel" @click="cancel">Annuler</button>
      </div>
    </div>

    <div v-if="notes.length > 0" class="sp-items-list">
      <div v-for="(note, i) in notes" :key="i" class="sp-note-item">
        <div class="note-top">
          <strong>{{ note.titre || "Sans titre" }}</strong>

          <span v-if="note.date_note" class="item-date">
            {{ formatDate(note.date_note) }}
          </span>
        </div>


        <p>
          {{ note.contenu }}
        </p>
        <span class="note-author">Rédigé par Dr. {{ user?.nom }}</span>

      </div>
    </div>

    <div v-else-if="!formVisible" class="empty-state">
      Aucune note enregistrée. Appuyez sur + pour en ajouter une.
    </div>
  </div>
</template>
