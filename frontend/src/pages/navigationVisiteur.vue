<script setup lang="ts">
import { ref } from "vue";

const menuOuvert = ref(false);
</script>

<template>
  <div class="vst-page-shell">
    <div class="vst-card">
      <header class="vst-header">
        <div class="nav-bar wrap">
          <div class="masthead">
            <router-link to="/" class="masthead-logo">
              <span class="masthead-icon" aria-hidden="true"></span>
              <span class="masthead-name">CyH</span>
            </router-link>
          </div>
          <nav class="nav-links">
            <router-link to="/">Accueil</router-link>
            <router-link to="/specialistes">Nos spécialistes</router-link>
            <router-link to="/rendezvous">Prendre rendez-vous</router-link>
          </nav>
          <router-link to="/seconnecter" class="nav-login">Se connecter</router-link>
          <button class="nav-hamburger" @click="menuOuvert = !menuOuvert" :aria-expanded="menuOuvert" aria-label="Menu">
            <span></span><span></span><span></span>
          </button>
        </div>
      </header>

      <main>
        <router-view />
      </main>
    </div>
  </div>
</template>
