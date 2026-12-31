<script setup lang="ts">
import { computed, onMounted, ref } from "vue";
 import { useUserStore } from "../../stores/useUserStore";
import { storeToRefs } from "pinia";
import { useRouter } from "vue-router";

import api from "../../api/axios";
import type { RDV  } from "@/Types/RDV";

const router = useRouter();

const authStore = useUserStore();
const { user } = storeToRefs(authStore);

const listeRDV = ref<RDV[]>([]);
const listeRDVAVenir = ref<RDV[]>([]);

const isLoading = ref(true);
const error = ref<string | null>(null);

const etatLabels: Record<string, string> = {
  P: "Planifié — le rdv est créé mais pas encore confirmé",
  C: "Confirmé — le patient a confirmé sa présence",
  A: "Annulé — le rdv a été annulé",
  T: "Terminé — la consultation a eu lieu",
};


function formatHeure(heure: string) {
  return heure ? heure.slice(0, 5) : "";
}

function formatDate(date: string) {
  if (!date) return "";
  return new Date(date).toLocaleDateString("fr-FR", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  });
}

function formatEtat(etat: string) {
  return etatLabels[etat] ?? etat;
}

const colonnes = computed(() => [
  { titre: "Rendez-vous du jour", items: listeRDV.value },
  { titre: "À venir", items: listeRDVAVenir.value },
]);

async function getListeRDV() {
  const token = localStorage.getItem("token");
  if (!token) {
    router.push("/seconnecter");
    return;
  }

  if (!user.value) {
    await authStore.userlogged();
  }
  const userlogged = user.value?.nom ?? "";

  isLoading.value = true;
  error.value = null;

  try {
    const [reponseRDVDUJOUR, reponseRDVAVenir] = await Promise.all([
      api.get(`/listeRDV`),
      api.get(`/listeRDVAVenir/${userlogged}`)
    ]);
    listeRDV.value = reponseRDVDUJOUR.data;
    listeRDVAVenir.value = reponseRDVAVenir.data;

    } catch (err) {
    error.value = "Impossible de charger les rendez-vous.";
    console.error(err);
  } finally {
    isLoading.value = false;
  }
}

onMounted(getListeRDV);
</script>

<template>
  <section class="rdvlist-page">

    <div class="rdvlist-legend">
      <span v-for="(label, code) in etatLabels" :key="code" class="rdvlist-legend-item">
        <span class="rdvlist-badge" :class="`rdvlist-badge-${code}`">{{ code }}</span>
        <span class="rdvlist-legend-text">{{ label }}</span>
      </span>
    </div>

    <p v-if="isLoading" class="rdvlist-status">Chargement des rendez-vous...</p>
    <p v-else-if="error" class="rdvlist-status rdvlist-status-error">{{ error }}</p>

    <div v-else class="rdvlist-columns">
      <div v-for="col in colonnes" :key="col.titre" class="rdvlist-column">
        <div class="rdvlist-column-header">
          <h2 class="rdvlist-column-title">{{ col.titre }}</h2>
          <span class="rdvlist-column-count">{{ col.items.length }}</span>
        </div>

        <div class="rdvlist-table-wrap">
          <div class="rdvlist-table">
            <div class="rdvlist-table-head">
              <span class="rdvlist-th">Patient</span>
              <span class="rdvlist-th">Date</span>
              <span class="rdvlist-th">Heure</span>
              <span class="rdvlist-th">Motif</span>
              <span class="rdvlist-th">État</span>
            </div>

            <template v-if="col.items.length > 0">
              <div v-for="rdv in col.items" :key="`${rdv.idPatient}-${rdv.rdVheure}`" class="rdvlist-row">
                <div class="rdvlist-cell rdvlist-cell-patient">
                   <div class="rdvlist-name-info">
                    <strong>{{ rdv.prenomPatient }} {{ rdv.nomPatient }}</strong>
                  </div>
                </div>
                <div class="rdvlist-cell rdvlist-cell-date">{{ formatDate(rdv.rdVdate) }}</div>
                <div class="rdvlist-cell rdvlist-cell-heure">{{ formatHeure(rdv.rdVheure) }}</div>
                <div class="rdvlist-cell rdvlist-cell-motif" :title="rdv.rdVmotif">
                  <span>{{ rdv.rdVmotif || "—" }}</span>
                </div>
                <div class="rdvlist-cell">
                  <span
                    class="rdvlist-badge"
                    :class="`rdvlist-badge-${rdv.rdVetat}`"
                    :title="formatEtat(rdv.rdVetat)"
                  >{{ rdv.rdVetat }}</span>
                </div>
              </div>
            </template>

            <div v-else class="rdvlist-empty">
              <div class="rdvlist-empty-icon">
                <svg width="52" height="52" viewBox="0 0 32 32" fill="none">
                  <rect x="4" y="7" width="24" height="21" rx="2" stroke="currentColor" stroke-width="1.2"/>
                  <path d="M4 13h24" stroke="currentColor" stroke-width="1.2"/>
                  <path d="M10 4v6M22 4v6" stroke="currentColor" stroke-width="1.2" stroke-linecap="round"/>
                </svg>
              </div>
              <p class="rdvlist-empty-title">Aucun rendez-vous</p>
            </div>
          </div>
        </div>
      </div>
    </div>

  </section>
</template>
