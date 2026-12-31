<script setup lang="ts">
import { computed, ref } from "vue";
import { useRoute } from "vue-router";

import type { Patient } from "@/Types/Patient";
import type { ContactUrgence } from "@/Types/ContactUrgence";
import type { Note } from "@/Types/Note";
import type { Prescription } from "@/Types/Prescription";

import patientInfos from "./patient/patientInfos.vue";
import patientAntecedents from "./patient/patientAntecedents.vue";
import patientContactUrg from "./patient/patientContactUrg.vue";
import patientNotes from "./patient/patientNotes.vue";
import patientPrescriptions from "./patient/patientPrescriptions.vue";

const route = useRoute();
const idPatient = computed(() => Number(route.params.id));

const patient = ref<Patient | null>(null);
const contact = ref<ContactUrgence | null>(null);
const notes = ref<Note[]>([]);
const prescriptions = ref<Prescription[]>([]);

const isLoading = ref(true);
const error = ref<string | null>(null);
const saveSuccess = ref(false);

const isSidePanelOpen = ref(false);
const sidePanelMode = ref<
  "notes" | "prescriptions" | "editInfo" | "editContact" | "editMedical"
>("notes");
const noteFormVisible = ref(false);
const prescriptionFormVisible = ref(false);

const initials = computed(() => {
  if (!patient.value) return "";
  const p = (patient.value.prenom || "").trim().charAt(0);
  const n = (patient.value.nom || "").trim().charAt(0);
  return (p + n).toUpperCase() || "?";
});

function flashSuccess() {
  saveSuccess.value = true;
  setTimeout(() => {
    saveSuccess.value = false;
  }, 3000);
}

function onPatientLoaded(p: Patient, c: ContactUrgence | null) {
  patient.value = p;
  contact.value = c;
  error.value = null;
  isLoading.value = false;
}

function onPatientLoadError(message: string) {
  error.value = message;
  isLoading.value = false;
}

function onInfoSaved(p: Patient) {
  patient.value = p;
  closeSidePanel();
  flashSuccess();
}

function onContactSaved(c: ContactUrgence) {
  contact.value = c;
  closeSidePanel();
  flashSuccess();
}

function onAntecedentsSaved(p: Patient) {
  patient.value = p;
  closeSidePanel();
  flashSuccess();
}

function onNotesLoaded(list: Note[]) {
  notes.value = list;
}

function onPrescriptionsLoaded(list: Prescription[]) {
  prescriptions.value = list;
}

function onNoteAdded() {
  noteFormVisible.value = false;
  flashSuccess();
}

function onPrescriptionAdded() {
  prescriptionFormVisible.value = false;
  flashSuccess();
}

function modifierInfo() {
  error.value = null;
  sidePanelMode.value = "editInfo";
  isSidePanelOpen.value = true;
}

function modifierContact() {
  error.value = null;
  sidePanelMode.value = "editContact";
  isSidePanelOpen.value = true;
}

function modifierMedical() {
  error.value = null;
  sidePanelMode.value = "editMedical";
  isSidePanelOpen.value = true;
}

function openNotesPanel() {
  sidePanelMode.value = "notes";
  noteFormVisible.value = false;
  isSidePanelOpen.value = true;
}

function openPrescriptionsPanel() {
  sidePanelMode.value = "prescriptions";
  prescriptionFormVisible.value = false;
  isSidePanelOpen.value = true;
}

function closeSidePanel() {
  isSidePanelOpen.value = false;
}

function toggleNoteForm() {
  noteFormVisible.value = !noteFormVisible.value;
}

function togglePrescriptionForm() {
  prescriptionFormVisible.value = !prescriptionFormVisible.value;
}
</script>
<template>
  <section class="patient-detail-page">
    <div v-if="saveSuccess" class="success-banner">
      Dossier patient mis à jour avec succès.
    </div>

    <div v-if="isLoading" class="patient-detail-loading">
      Chargement du dossier patient...
    </div>

    <div v-else-if="error && !patient" class="error-banner">
      {{ error }}
    </div>

    <div v-show="!isLoading" class="patient-detail-card">
      <!-- IDENTITÉ PATIENT -->
      <header class="patient-header">
        <div class="patient-avatar">{{ initials }}</div>

        <div class="patient-header-info">
          <h2>{{ patient?.prenom }} {{ patient?.nom?.toUpperCase() }}</h2>
        </div>

        <!-- ACCÈS RAPIDES -->
        <div class="quick-access-bar">
          <button class="quick-pill" @click="openNotesPanel">
            <span v-if="notes.length" class="qs-count">
              {{ notes.length }}
            </span>

            <span class="qs-icon qs-icon-notes">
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
                  d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"
                />
                <polyline points="14 2 14 8 20 8" />
                <line x1="16" y1="13" x2="8" y2="13" />
                <line x1="16" y1="17" x2="8" y2="17" />
                <line x1="10" y1="9" x2="8" y2="9" />
              </svg>
            </span>

            <span class="qs-label"> Notes </span>
          </button>

          <button class="quick-pill" @click="openPrescriptionsPanel">
            <span v-if="prescriptions.length" class="qs-count">
              {{ prescriptions.length }}
            </span>

            <span class="qs-icon qs-icon-presc">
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
                <rect x="3" y="3" width="7" height="18" rx="3" />
                <rect x="14" y="3" width="7" height="18" rx="3" />
                <line x1="3" y1="12" x2="10" y2="12" />
              </svg>
            </span>

            <span class="qs-label"> Prescriptions </span>
          </button>
        </div>
      </header>

      <!-- LAYOUT -->
      <div class="patient-layout">
        <patientInfos
          :patient-id="idPatient"
          @loaded="onPatientLoaded"
          @error="onPatientLoadError"
          @edit="modifierInfo"
        />

        <patientAntecedents
          :patient-id="idPatient"
          :patient="patient"
          @edit="modifierMedical"
        />

        <patientContactUrg
          :patient-id="idPatient"
          :contact="contact"
          @edit="modifierContact"
        />
      </div>
    </div>
    <!-- PANEL LATÉRAL -->
    <div
      v-if="isSidePanelOpen"
      class="side-panel-overlay"
      @click="closeSidePanel"
    ></div>

    <div class="side-panel" :class="{ 'side-panel-open': isSidePanelOpen }">
      <div class="side-panel-header">
        <div>
          <h2>
            <template v-if="sidePanelMode === 'editInfo'">
              Informations personnelles
            </template>

            <template v-else-if="sidePanelMode === 'editContact'">
              Contact d'urgence
            </template>

            <template v-else-if="sidePanelMode === 'editMedical'">
              Antécédents médicaux
            </template>

            <template v-else-if="sidePanelMode === 'notes'">
              Notes cliniques
            </template>

            <template v-else-if="sidePanelMode === 'prescriptions'">
              Prescriptions
            </template>
          </h2>

          <span> {{ patient?.prenom }} {{ patient?.nom }} </span>
        </div>

        <div class="sp-header-actions">
          <button
            v-if="sidePanelMode === 'notes'"
            class="sp-add-btn"
            :class="{ 'sp-add-btn-open': noteFormVisible }"
            @click="toggleNoteForm"
          >
            {{ noteFormVisible ? "−" : "+" }}
          </button>

          <button
            v-if="sidePanelMode === 'prescriptions'"
            class="sp-add-btn"
            :class="{ 'sp-add-btn-open': prescriptionFormVisible }"
            @click="togglePrescriptionForm"
          >
            {{ prescriptionFormVisible ? "−" : "+" }}
          </button>

          <button class="btn-close" @click="closeSidePanel">×</button>
        </div>
      </div>

      <div class="side-panel-content">
        <!-- NOTES -->
        <patientNotes
          v-show="sidePanelMode === 'notes'"
          :patient-id="idPatient"
          :form-visible="noteFormVisible"
          @loaded="onNotesLoaded"
          @added="onNoteAdded"
          @cancel="toggleNoteForm"
        />
        <!-- PRESCRIPTIONS -->
        <patientPrescriptions
          v-show="sidePanelMode === 'prescriptions'"
          :patient-id="idPatient"
          :form-visible="prescriptionFormVisible"
          @loaded="onPrescriptionsLoaded"
          @added="onPrescriptionAdded"
          @cancel="togglePrescriptionForm"
        />
        <!-- INFOS -->
        <template v-if="sidePanelMode === 'editInfo'">
          <patientInfos
            mode="edit"
            :patient-id="idPatient"
            :patient="patient"
            @saved="onInfoSaved"
            @cancel="closeSidePanel"
          />
        </template>
        <!-- CONTACT -->
        <template v-if="sidePanelMode === 'editContact'">
          <patientContactUrg
            mode="edit"
            :patient-id="idPatient"
            :contact="contact"
            @saved="onContactSaved"
            @cancel="closeSidePanel"
          />
        </template>
        <!-- MÉDICAL -->
        <template v-if="sidePanelMode === 'editMedical'">
          <patientAntecedents
            mode="edit"
            :patient-id="idPatient"
            :patient="patient"
            @saved="onAntecedentsSaved"
            @cancel="closeSidePanel"
          />
        </template>
      </div>
    </div>
  </section>
</template>
