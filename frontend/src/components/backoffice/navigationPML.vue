<script setup lang="ts">
import { onMounted } from "vue";
import { useUserStore } from "../../stores/useUserStore";
import { storeToRefs } from "pinia";
import { useRoute, useRouter } from "vue-router";

const authStore = useUserStore();
const { user } = storeToRefs(authStore);
const route = useRoute();

const router = useRouter();
function handleLogout() {
  authStore.logout();
  router.push("/seconnecter");
}


const pageTitles: Record<string, string> = {
  dashboardM: "Tableau de bord",
  GestionPatient: "Gestion médicale",
  agenda: "Planning médical",
  messagerie: "Messagerie privée",
  patient: "Dossier médical",
  FormulaireAjout: "Création d'un dossier",
  EspacePersonnel: "Paramètres",
};

const getPageTitle = () => pageTitles[route.name as string] || "Espace privé";

const getInitials = () => {
  const p = user.value?.prenom ?? "";
  return p.charAt(0).toUpperCase() || "?";
};

onMounted(async () => {
  await authStore.userlogged();
});

</script>

<template>
  <div class="dashboard-layout">
    <!-- SIDEBAR -->
    <aside class="sidebar">

      <!-- Avatar utilisateur -->
      <div class="sidebar-user">
        <div class="user-avatar-circle">{{ getInitials() }}</div>
        <div class="user-meta">
          <span class="user-hello">Bonjour,</span>
          <span class="user-name">{{ user?.prenom }}</span>
        </div>
      </div>

      <!-- Navigation -->
      <nav class="sidebar-menu">
        <router-link to="/app/dashboardM">
          <img src="../../assets/window.png" width="20" alt="" />
          Tableau de bord
        </router-link>
        <router-link to="/app/GestionPatient">
          <img src="../../assets/patient.png" width="20" alt="" />
          Patients
        </router-link>
        <router-link to="/app/agenda">
          <img src="../../assets/calendar__.png" width="20" alt="" />
          Agenda
        </router-link>
        <router-link to="/app/messagerie">
          <img src="../../assets/chatting.png" width="20" alt="" />
          Messages
        </router-link>
      </nav>

      <button class="sidebar-logout" for="deconnexion" @click="handleLogout">
        <i class="fas fa-right-from-bracket"></i>
        Déconnexion
      </button>
    </aside>

    <!-- CONTENU PRINCIPAL -->
    <div class="main-content">
      <!-- TOPBAR -->
      <header class="topbar">
        <div class="topbar-title-block">
          <p class="topbar-page">Espace privé</p>
          <h1>{{ getPageTitle() }}</h1>
        </div>

        <div class="topbar-right">
          <div class="topbar-date">
            {{
              new Date().toLocaleDateString("fr-FR", {
                weekday: "long",
                day: "numeric",
                month: "long",
                year: "numeric",
              })
            }}
          </div>
        </div>
      </header>

      <main class="dashboard-content">
        <router-view />
      </main>
    </div>
  </div>
</template>


<style scoped>
/* ── Marque / logo ── */
.sidebar-brand {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 0 10px 22px;
  border-bottom: 1px solid rgba(255, 255, 255, 0.12);
  margin-bottom: 0;
}

.brand-icon {
  width: 36px;
  height: 36px;
  border-radius: 10px;
  background: rgba(255, 255, 255, 0.15);
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.brand-label {
  color: #ffffff;
  font-size: 0.78rem;
  font-weight: 700;
  line-height: 1.3;
  letter-spacing: 0.01em;
}

/* ── Utilisateur ── */
.sidebar-user {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 18px 10px 20px;
  border-bottom: 1px solid rgba(255, 255, 255, 0.10);
  margin-bottom: 20px;
}

.user-avatar-circle {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  background: rgba(255, 255, 255, 0.18);
  border: 2px solid rgba(255, 255, 255, 0.25);
  color: #ffffff;
  font-size: 0.95rem;
  font-weight: 700;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.user-meta {
  display: flex;
  flex-direction: column;
  gap: 1px;
}

.user-hello {
  color: rgba(255, 255, 255, 0.50);
  font-size: 0.68rem;
  font-weight: 500;
  text-transform: uppercase;
  letter-spacing: 0.08em;
}

.user-name {
  color: #ffffff;
  font-size: 0.9rem;
  font-weight: 700;
}

/* ── Icônes du menu ── */
.sidebar-menu img {
  filter: brightness(0) invert(1);
  opacity: 0.65;
  flex-shrink: 0;
}

.sidebar-menu a:hover img,
.sidebar-menu a.router-link-active img {
  opacity: 1;
}

/* ── Topbar ── */
.topbar-title-block {
  display: flex;
  flex-direction: column;
  gap: 2px;
}
</style>
