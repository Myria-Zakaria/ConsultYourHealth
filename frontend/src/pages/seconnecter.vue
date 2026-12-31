<script setup lang="ts">
import { ref } from "vue";
import router from ".././router/router";
import { useUserStore } from "../stores/useUserStore.ts";
import pied from "../pages/footer.vue";

const identifiant = ref("");
const mdp = ref("");
const errorMessage = ref("");

const userStore = useUserStore();

async function userLogin() {
  errorMessage.value = "";

  if (!identifiant.value.trim() || !mdp.value.trim()) {
    errorMessage.value = "Veuillez remplir tous les champs obligatoires";
    return;
  }

  try {
    await userStore.connexion({
      login: identifiant.value,
      mdp: mdp.value,
    });

    const dashboards: Record<string, string> = {
      M: "/app/dashboardM",
      I: "/app/dashboardS",
    };

    router.push(dashboards[userStore.role ?? ""] ?? "/seconnecter");
  } catch (error) {
    errorMessage.value = "Identifiant ou mot de passe incorrect";
  }
}
</script>

<template>
  <div class="login-page">
    <div class="login-container login-container--solo">

      <div class="login-card">
        <h2>Connexion</h2>
        <p class="sub">Espace patient sécurisé</p>

        <div v-if="errorMessage" class="error lc-error">
          <svg width="14" height="14" viewBox="0 0 16 16" fill="none" flex-shrink="0">
            <circle cx="8" cy="8" r="6.5" stroke="currentColor" stroke-width="1.3"/>
            <path d="M8 5v3M8 10.5h.01" stroke="currentColor" stroke-width="1.4" stroke-linecap="round"/>
          </svg>
          {{ errorMessage }}
        </div>

        <div class="lc-input-wrap">
          <svg class="lc-input-icon" width="15" height="15" viewBox="0 0 24 24" fill="none" aria-hidden="true">
            <path d="M20 21v-2a4 4 0 00-4-4H8a4 4 0 00-4 4v2" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>
            <circle cx="12" cy="7" r="4" stroke="currentColor" stroke-width="1.8"/>
          </svg>
          <input v-model="identifiant" type="text" placeholder="Email ou identifiant" class="lc-input" />
        </div>

        <div class="lc-input-wrap">
          <svg class="lc-input-icon" width="15" height="15" viewBox="0 0 24 24" fill="none" aria-hidden="true">
            <rect x="3" y="11" width="18" height="11" rx="2" stroke="currentColor" stroke-width="1.8"/>
            <path d="M7 11V7a5 5 0 0110 0v4" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/>
          </svg>
          <input v-model="mdp" type="password" placeholder="Mot de passe" class="lc-input" @keyup.enter="userLogin" />
        </div>

        <button @click="userLogin">
          <span>Se connecter</span>
        </button>

        <div class="links">
          <a href="#">Mot de passe oublié ?</a>
          <a href="#">Créer un compte</a>
        </div>

        <div class="login-card-footer">
          <svg width="14" height="14" viewBox="0 0 16 16" fill="none" aria-hidden="true">
            <rect x="3" y="7" width="10" height="8" rx="1.5" stroke="currentColor" stroke-width="1.3"/>
            <path d="M5 7V5a3 3 0 016 0v2" stroke="currentColor" stroke-width="1.3" stroke-linecap="round"/>
          </svg>
          Données protégées et confidentielles
        </div>
      </div>

    </div>
  </div>
  <pied />
</template>
