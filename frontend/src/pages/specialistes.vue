<script setup lang="ts">
import { ref, computed, onMounted } from "vue";
import pied from "./footer.vue";
import type { Specialiste } from "@/Types/Specialistes.ts";
import api from "../api/axios.ts";

 const specialites = ref<Specialiste[]>([]);

async function getSpecialites() {
  try {
    const reponse = await api.get("/listeSpecialistes");
    specialites.value = reponse.data;
  } catch (error) {
    console.error("Erreur récupération spécialistes", error);
  }
}

const specialitesTriees = computed(() =>
  [...specialites.value].sort((a, b) =>
    `${a.prenom} ${a.nom}`.localeCompare(`${b.prenom} ${b.nom}`)
  )
);

const specialtyIcons: Record<string, string> = {
  "médecine générale": `<circle cx="12" cy="12" r="9" stroke="currentColor" stroke-width="1.8"/><path d="M12 8v8M8 12h8" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>`,
  "cardiologie": `<path d="M12 21c-4.5-3-8-6.4-8-10.2C4 8 6 6 8.4 6c1.7 0 3 .9 3.6 2.2C12.6 6.9 13.9 6 15.6 6 18 6 20 8 20 10.8 20 14.6 16.5 18 12 21z" stroke="currentColor" stroke-width="1.8" stroke-linejoin="round"/>`,
  "pédiatrie": `<circle cx="12" cy="12" r="8" stroke="currentColor" stroke-width="1.8"/><circle cx="9" cy="10" r="1" fill="currentColor"/><circle cx="15" cy="10" r="1" fill="currentColor"/><path d="M8.5 14c1 1.2 2.2 1.8 3.5 1.8s2.5-.6 3.5-1.8" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>`,
  "dermatologie": `<path d="M12 3s6 7.2 6 11.2A6 6 0 016 14.2C6 10.2 12 3 12 3z" stroke="currentColor" stroke-width="1.8" stroke-linejoin="round"/>`,
  "gynécologie": `<circle cx="12" cy="9" r="6" stroke="currentColor" stroke-width="1.8"/><path d="M12 15v6M9 19h6" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>`,
  "ophtalmologie": `<path d="M2 12s4-6.5 10-6.5S22 12 22 12s-4 6.5-10 6.5S2 12 2 12z" stroke="currentColor" stroke-width="1.8" stroke-linejoin="round"/><circle cx="12" cy="12" r="3" stroke="currentColor" stroke-width="1.8"/>`,
  "orl": `<path d="M4 10v4h3l4 4V6l-4 4H4z" stroke="currentColor" stroke-width="1.8" stroke-linejoin="round"/><path d="M15 9a4 4 0 010 6M18 6a8 8 0 010 12" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>`,
  "infirmier": `<path d="M12 3l7 3v6c0 5-3 8-7 9-4-1-7-4-7-9V6l7-3z" stroke="currentColor" stroke-width="1.8" stroke-linejoin="round"/><path d="M12 8v6M9 11h6" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>`,
  "administration": `<rect x="2" y="7" width="20" height="14" rx="2" stroke="currentColor" stroke-width="1.8"/><path d="M16 21V5a2 2 0 00-2-2h-4a2 2 0 00-2 2v16" stroke="currentColor" stroke-width="1.8"/>`,
};
const defaultIcon = `<path d="M12 21c-4.4 0-8-3.6-8-8V7l8-4 8 4v6c0 4.4-3.6 8-8 8z" stroke="currentColor" stroke-width="1.8" stroke-linejoin="round"/><path d="M9 12l2 2 4-4" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"/>`;

function specIcon(specialisation: string | null) {
  if (!specialisation) return defaultIcon;
  return specialtyIcons[specialisation.toLowerCase()] ?? defaultIcon;
}

function initials(spec: Specialiste) {
  return `${spec.prenom?.[0] ?? ""}${spec.nom?.[0] ?? ""}`.toUpperCase();
}

 onMounted(getSpecialites);


</script>

<template>
  <main class="sp-page">

    <!-- ——— HERO ——— -->
    <header class="sp-hero">
      <div class="wrap sp-hero-wrap">
        <h1 class="sp-title">
          Trouvez le spécialiste<br />
          <span class="sp-hl">qu'il vous faut</span>
        </h1>
        <p class="sp-lead">
          Prenez soin de votre santé avec nos spécialités médicales.
          Bénéficiez d'une prise en charge rapide, d'un suivi personnalisé et
          d'experts dédiés à votre bien-être.
        </p>

      </div>
    </header>

    <!-- ——— TABLEAU DES SPÉCIALISTES ——— -->
    <section id="annuaire" class="sp-dashboard-wrap">
      <div class="wrap">
        <div class="sp-section-head">
           <h2>Notre équipe de spécialistes</h2>
        </div>

        <!-- Grille de cartes -->
        <div v-if="specialitesTriees.length" class="sp-grid">
          <div v-for="spec in specialitesTriees" :key="spec.idSpecialistes" class="sp-card">
            <div class="sp-card-top">
              <div class="sp-card-avatar">{{ initials(spec) }}</div>
              <div class="sp-card-name">Dr {{ spec.prenom }} {{ spec.nom }}</div>
            </div>
            <div v-if="spec.specialisation" class="sp-card-spec">
              <svg width="15" height="15" viewBox="0 0 24 24" fill="none" v-html="specIcon(spec.specialisation)"></svg>
              {{ spec.specialisation }}
            </div>
            <p v-if="spec.presentation" class="sp-card-detail">{{ spec.presentation }}</p>
            <div class="sp-card-footer">
              <router-link to="/rendezvous" class="sp-card-btn">Prendre rendez-vous</router-link>
            </div>
          </div>
        </div>
<p v-else class="sp-no-result">
  De nouveaux spécialistes seront bientôt disponibles. Nous mettons régulièrement notre liste à jour. Revenez prochainement !
</p>      </div>
    </section>

    <pied />
  </main>
</template>
