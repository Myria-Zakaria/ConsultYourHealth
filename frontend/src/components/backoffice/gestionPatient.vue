
<script setup lang="ts">
import { computed, onMounted, ref } from "vue";
import type { Patient } from "../../Types/Patient.ts";
import router from "../../router/router.ts";
import api from "../../api/axios.ts";

const listePatients = ref<Patient[]>([]);
const pageActuelle = ref(1);
const patientsParPage = 6;
const recherche = ref("");

const erreurSuppression = ref<string | null>(null);
const suppressionEnCours = ref<number | null>(null);

async function getPatients() {
  try {
    const reponse = await api.get("GestionPatient");
    listePatients.value = reponse.data;
  } catch (error) {
    console.error("Erreur récupération patients", error);
  }
}

async function softSuppression(identifiant: number) {
  const confirmation = confirm(
    "Voulez-vous vraiment désactiver ce dossier patient ?"
  );

  if (!confirmation) return;

  erreurSuppression.value = null;
  suppressionEnCours.value = identifiant;

  try {
    await api.put(`softDelete/${identifiant}`);

    listePatients.value = listePatients.value.filter(
      (p) => p.idPatient !== identifiant
    );

    if (pageActuelle.value > totalPages.value) {
      pageActuelle.value = Math.max(1, totalPages.value);
    }
  } catch (error: any) {
    if (error.response?.status === 401) {
      localStorage.removeItem("token");
      router.push("/seconnecter");
      return;
    }

    if (error.response?.status === 404) {
      erreurSuppression.value =
        "Ce patient n'existe plus ou a déjà été désactivé.";

      listePatients.value = listePatients.value.filter(
        (p) => p.idPatient !== identifiant
      );

      return;
    }

    console.error(
      "Erreur lors de la désactivation du dossier patient",
      error
    );

    erreurSuppression.value =
      "Impossible de désactiver ce dossier patient. Réessayez.";
  } finally {
    suppressionEnCours.value = null;
  }
}

const patientsFiltres = computed(() => {
  const q = recherche.value.trim().toLowerCase();

  if (!q) return listePatients.value;

  return listePatients.value.filter((p) => {
    const nomComplet = `${p.prenom ?? ""} ${p.nom ?? ""}`.toLowerCase();

    return (
      nomComplet.includes(q) ||
      (p.numero ?? "").includes(q) ||
      (p.ville ?? "").toLowerCase().includes(q)
    );
  });
});

const totalPages = computed(() =>
  Math.max(1, Math.ceil(patientsFiltres.value.length / patientsParPage))
);

const patientsAffiches = computed(() => {
  const debut = (pageActuelle.value - 1) * patientsParPage;
  return patientsFiltres.value.slice(debut, debut + patientsParPage);
});

const debutAffichage = computed(() =>
  patientsFiltres.value.length === 0
    ? 0
    : (pageActuelle.value - 1) * patientsParPage + 1
);

const finAffichage = computed(() =>
  Math.min(pageActuelle.value * patientsParPage, patientsFiltres.value.length)
);

const pagesVisibles = computed(() => {
  const pages: number[] = [];

  const debut = Math.max(1, pageActuelle.value - 1);
  const fin = Math.min(totalPages.value, pageActuelle.value + 1);

  for (let i = debut; i <= fin; i++) {
    pages.push(i);
  }

  return pages;
});

function changerPage(page: number) {
  if (page >= 1 && page <= totalPages.value) {
    pageActuelle.value = page;
  }
}

function onRecherche() {
  pageActuelle.value = 1;
}

function numeroFormate(id: number) {
  return `#${String(id).padStart(4, "0")}`;
}

function ouvrirDossier(idPatient: number) {
  router.push(`/app/infosPatient/${idPatient}`);
}

onMounted(getPatients);
</script>


<template>
  <section class="patients-dashboard">
    <!-- En-tête avec titre et bouton -->
    <div class="patients-header">

    </div>


    <!-- Statistiques -->
    <div class="patients-stats">
      <div class="patients-stat">
        <div class="patients-stat-icon patients-stat-icon-primary">
          <svg width="20" height="20" viewBox="0 0 24 24" fill="none">
            <path d="M17 21v-2a4 4 0 00-4-4H5a4 4 0 00-4 4v2" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>
            <circle cx="9" cy="7" r="4" stroke="currentColor" stroke-width="1.8"/>
            <path d="M23 21v-2a4 4 0 00-3-3.87M16 3.13a4 4 0 010 7.75" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>
          </svg>
        </div>
        <div class="patients-stat-content">
          <span class="patients-stat-label">Total patients</span>
          <span class="patients-stat-value">{{ listePatients.length }}</span>
        </div>

      </div>

      <div class="patients-stat">
        <div class="patients-stat-icon patients-stat-icon-accent">
          <svg width="20" height="20" viewBox="0 0 24 24" fill="none">
            <path d="M22 2L11 13" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M22 2L15 22l-4-9-9-4 20-7z" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"/>
          </svg>
        </div>
        <div class="patients-stat-content">
          <span class="patients-stat-label">Résultats</span>
          <span class="patients-stat-value">{{ patientsFiltres.length }}</span>
        </div>

      </div>


      <div class="patients-stat">
        <div class="patients-stat-icon patients-stat-icon-muted">
          <svg width="20" height="20" viewBox="0 0 24 24" fill="none">
            <circle cx="12" cy="12" r="10" stroke="currentColor" stroke-width="1.8"/>
            <path d="M12 6v6l4 2" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>
          </svg>
        </div>
        <div class="patients-stat-content">
          <span class="patients-stat-label">Par page</span>
          <span class="patients-stat-value">{{ patientsParPage }}</span>
        </div>
      </div>
         <router-link to="/app/ajouterPatient" class="patients-btn-add">
        <svg width="18" height="18" viewBox="0 0 24 24" fill="none">
          <circle cx="12" cy="12" r="10" stroke="currentColor" stroke-width="2"/>
          <path d="M12 8v8M8 12h8" stroke="currentColor" stroke-width="2" stroke-linecap="round"/>
        </svg>
        Ajouter un patient
      </router-link>
    </div>

    <!-- Bannière d'erreur -->
    <div v-if="erreurSuppression" class="patients-error">
      <svg width="18" height="18" viewBox="0 0 24 24" fill="none">
        <circle cx="12" cy="12" r="10" stroke="currentColor" stroke-width="2"/>
        <path d="M12 8v4M12 16h.01" stroke="currentColor" stroke-width="2" stroke-linecap="round"/>
      </svg>
      {{ erreurSuppression }}
    </div>

    <!-- Tableau -->
    <div class="patients-table-wrap">
      <div class="patients-table">
        <!-- En-tête du tableau -->
        <div class="patients-table-head">
          <span class="patients-th patients-th-name">Patient</span>
          <span class="patients-th patients-th-age">Âge</span>
          <span class="patients-th patients-th-blood">Groupe</span>
          <span class="patients-th patients-th-phone">Téléphone</span>
          <span class="patients-th patients-th-action">Action</span>
        </div>

        <!-- Lignes -->
        <template v-if="patientsAffiches.length > 0">
          <div
            v-for="patient in patientsAffiches"
            :key="patient.idPatient"
            class="patients-row"
            @click="ouvrirDossier(patient.idPatient)"
          >
            <div class="patients-cell patients-cell-name">

              <div class="patients-name-info">
                <strong>{{ patient.prenom }} {{ patient.nom }}</strong>
                <span>
                  {{ patient.sexe === "F" ? "Femme" : patient.sexe === "M" ? "Homme" : "—" }}
                  · {{ numeroFormate(patient.idPatient) }}
                  <template v-if="patient.ville"> · {{ patient.ville }}</template>
                </span>
              </div>
            </div>

            <div class="patients-cell patients-cell-age">
              {{ patient.age ? patient.age + " ans" : "—" }}
            </div>

            <div class="patients-cell patients-cell-blood">
              <span v-if="patient.groupeSanguin" class="patients-blood">
                {{ patient.groupeSanguin }}
              </span>
              <span v-else class="patients-blood-empty">—</span>
            </div>

            <div class="patients-cell patients-cell-phone">
              {{ patient.numero || "—" }}
            </div>

            <div class="patients-cell patients-cell-action">
              <button
                v-if="suppressionEnCours !== patient.idPatient"
                class="patients-btn-delete"
                @click.stop="softSuppression(patient.idPatient)"
                title="Désactiver le dossier"
              >
                <svg width="18" height="18" viewBox="0 0 24 24" fill="none">
                  <path d="M3 6h18M8 6V4a2 2 0 012-2h4a2 2 0 012 2v2" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>
                  <path d="M19 6l-1.5 14.5a2 2 0 01-2 1.5h-7a2 2 0 01-2-1.5L5 6" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>
                </svg>
              </button>
              <span v-else class="patients-loading">⋯</span>
            </div>
          </div>
        </template>

        <!-- État vide -->
        <div v-else class="patients-empty">
          <div class="patients-empty-icon">
            <svg width="48" height="48" viewBox="0 0 32 32" fill="none">
              <circle cx="16" cy="16" r="15" stroke="currentColor" stroke-width="1.2"/>
              <circle cx="16" cy="12" r="4" stroke="currentColor" stroke-width="1.2"/>
              <path d="M6 26c0-5 4.5-8 10-8s10 3 10 8" stroke="currentColor" stroke-width="1.2" stroke-linecap="round"/>
            </svg>
          </div>
          <p class="patients-empty-title">
            {{ recherche ? "Aucun résultat" : "Aucun patient" }}
          </p>
          <p class="patients-empty-sub">
            {{
              recherche
                ? `Aucun patient ne correspond à "${recherche}"`
                : "Commencez par ajouter un premier patient."
            }}
          </p>
          <router-link
            v-if="!recherche"
            to="/app/ajouterPatient"
            class="patients-btn-primary"
          >
            Ajouter un patient
          </router-link>
          <button
            v-else
            @click="recherche = ''; onRecherche()"
            class="patients-btn-secondary"
          >
            Effacer la recherche
          </button>
        </div>
      </div>
    </div>

    <!-- Pied de tableau -->
    <div v-if="patientsFiltres.length > 0" class="patients-footer">
      <span class="patients-footer-info">
        Affichage <strong>{{ debutAffichage }}–{{ finAffichage }}</strong>
        sur <strong>{{ patientsFiltres.length }}</strong> patients
      </span>

      <div class="patients-pagination">
        <button
          class="patients-page-btn"
          @click="changerPage(pageActuelle - 1)"
          :disabled="pageActuelle === 1"
        >
          <svg width="16" height="16" viewBox="0 0 24 24" fill="none">
            <path d="M15 19l-7-7 7-7" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          </svg>
        </button>

        <button
          v-for="page in pagesVisibles"
          :key="page"
          class="patients-page-btn"
          :class="{ 'patients-page-btn-active': page === pageActuelle }"
          @click="changerPage(page)"
        >
          {{ page }}
        </button>

        <button
          class="patients-page-btn"
          @click="changerPage(pageActuelle + 1)"
          :disabled="pageActuelle === totalPages"
        >
          <svg width="16" height="16" viewBox="0 0 24 24" fill="none">
            <path d="M9 19l7-7-7-7" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          </svg>
        </button>
      </div>
    </div>
  </section>
</template>
