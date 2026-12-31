<script setup lang="ts">
import pied from "../pages/footer.vue";

const steps = [
  {
    titre: "Choisissez votre spécialité",
    desc: "Sélectionnez le domaine médical qui correspond à vos besoins parmi nos 8 spécialités disponibles.",
  },
  {
    titre: "Indiquez vos disponibilités",
    desc: "Précisez la date, le créneau horaire et le praticien que vous préférez pour votre consultation.",
  },
  {
    titre: "Recevez votre confirmation",
    desc: "Notre équipe vous contacte dans les 24h pour confirmer le rendez-vous et vous envoyer les informations pratiques.",
  },
];
</script>

<template>
  <main class="rdv-page">

    <!-- ——— HERO + ÉTAPES ——— -->
    <section class="rdv-hero" id="etapes">
      <div class="rdv-hero-wrap">
        <h1 class="rdv-title">
          Réservez votre consultation médicale
        </h1>

         <div class="rdv-steps">
          <div class="rdv-step" v-for="(s, i) in steps" :key="i">
            <div class="rdv-step-num">{{ i + 1 }}</div>
            <h3 class="rdv-step-title">{{ s.titre }}</h3>
            <p class="rdv-step-desc">{{ s.desc }}</p>
          </div>
        </div>
      </div>
    </section>

    <!-- ——— FORMULAIRE ——— -->
    <section class="rdv-booking section-light" id="reservation">
      <div class="rdv-booking-wrap">

        <div class="rdv-booking-side">
           <h2 class="rdv-booking-title">Réservez votre rendez-vous</h2>
          <p class="rdv-booking-desc">
            Renseignez vos informations. Notre équipe vous contacte
            dans les 24 heures pour confirmer le créneau.
          </p>
          <ul class="rdv-perks">
            <li>
              <svg class="rdv-perk-icon" width="16" height="16" viewBox="0 0 24 24" fill="none">
                <circle cx="12" cy="12" r="10" stroke="currentColor" stroke-width="1.8"/>
                <path d="M12 6v6l4 2" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>
              </svg>
              <span>Réponse sous 24 heures</span>
            </li>
            <li>
              <svg class="rdv-perk-icon" width="16" height="16" viewBox="0 0 24 24" fill="none">
                <path d="M12 2L3 7v5c0 4.4 3.8 8.5 9 9.5 5.2-1 9-5.1 9-9.5V7L12 2z" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"/>
                <path d="M9 12l2 2 4-4" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
              </svg>
              <span>100% confidentiel</span>
            </li>
            <li>
              <svg class="rdv-perk-icon" width="16" height="16" viewBox="0 0 24 24" fill="none">
                <rect x="5" y="2" width="14" height="20" rx="2" stroke="currentColor" stroke-width="1.8"/>
                <path d="M9 7h6M9 11h6M9 15h3" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>
              </svg>
              <span>Rappel automatique SMS</span>
            </li>
            <li>
              <svg class="rdv-perk-icon" width="16" height="16" viewBox="0 0 24 24" fill="none">
                <path d="M18 6L6 18M6 6l12 12" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>
              </svg>
              <span>Annulation sans frais</span>
            </li>
          </ul>
          <div class="rdv-phone">
            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" aria-hidden="true">
              <path d="M22 16.92v3a2 2 0 01-2.18 2 19.79 19.79 0 01-8.63-3.07A19.5 19.5 0 013.07 9.69a19.79 19.79 0 01-3.07-8.67A2 2 0 012 .82h3a2 2 0 012 1.72c.127.96.361 1.903.7 2.81a2 2 0 01-.45 2.11L6.09 8.91a16 16 0 006 6l1.27-1.27a2 2 0 012.11-.45c.907.339 1.85.573 2.81.7A2 2 0 0122 16.92z" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"/>
            </svg>
            <span>Une question ? <strong>01 23 45 67 89</strong></span>
          </div>
        </div>

        <form class="rdv-form">
          <div class="rdv-form-group">
            <h3>Informations personnelles</h3>
            <span class="rdv-form-note">* Champs obligatoires</span>
          </div>

          <div class="rdv-row">
            <div class="rdv-field">
              <label>Prénom <span class="rdv-req">*</span></label>
              <input type="text" placeholder="Votre prénom" />
            </div>
            <div class="rdv-field">
              <label>Nom <span class="rdv-req">*</span></label>
              <input type="text" placeholder="Votre nom" />
            </div>
          </div>
          <div class="rdv-row">
            <div class="rdv-field">
              <label>Email <span class="rdv-req">*</span></label>
              <input type="email" placeholder="vous@exemple.com" />
            </div>
            <div class="rdv-field">
              <label>Téléphone <span class="rdv-req">*</span></label>
              <input type="tel" placeholder="+33 6 XX XX XX XX" />
            </div>
          </div>

          <hr class="rdv-sep" />

          <div class="rdv-form-group">
            <h3>Détails du rendez-vous</h3>
          </div>

          <div class="rdv-row">
            <div class="rdv-field">
              <label>Spécialité <span class="rdv-req">*</span></label>
              <select>
                <option value="">Sélectionner…</option>
                <option>Cardiologie</option>
                <option>Dermatologie</option>
                <option>Pédiatrie</option>
                <option>Gynécologie</option>
                <option>Ophtalmologie</option>
                <option>Psychologie</option>
                <option>Dentisterie</option>
                <option>Kinésithérapie</option>
              </select>
            </div>
            <div class="rdv-field">
              <label>Date préférée <span class="rdv-req">*</span></label>
              <input type="date" />
            </div>
          </div>




          <button type="submit" class="rdv-submit">
            <span>Lancer la recherche</span>
            <svg width="16" height="16" viewBox="0 0 24 24" fill="none" aria-hidden="true">
              <path d="M5 12h14M12 5l7 7-7 7" stroke="currentColor" stroke-width="2.5" stroke-linecap="round"/>
            </svg>
          </button>

          <p class="rdv-privacy">
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" aria-hidden="true">
              <rect x="3" y="11" width="18" height="11" rx="2" stroke="currentColor" stroke-width="1.8"/>
              <path d="M7 11V7a5 5 0 0110 0v4" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>
            </svg>
            Vos données sont chiffrées et ne seront jamais partagées.
          </p>
        </form>

      </div>
    </section>

  </main>
  <pied />
</template>
