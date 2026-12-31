import { createWebHistory, createRouter } from "vue-router";


import Index from "../index.vue";
import Specialistes from "../pages/specialistes.vue";
import SeConnecter from "../pages/seconnecter.vue";
import rendezvous from "../pages/rendezvous.vue";


import GestionPatient from "../components/backoffice/gestionPatient.vue";
import FormulaireAjout from "../components/backoffice/formulaire_ajout.vue";
import DashboardM from "../components/backoffice/dashboardM.vue";
import DashboardS from "../components/backoffice/dashboardS.vue";
import PatientDetails from "../components/backoffice/PatientDetails.vue";
import NavigationPML from "../components/backoffice/navigationPML.vue";
import navigationVisiteur from "../pages/navigationVisiteur.vue";
import Messagerie from "../components/backoffice/messagerie.vue";
  import Agenda from "../components/backoffice/agenda.vue";
 import { useUserStore } from "../stores/useUserStore.ts";

const publicRoutes = [
  {
    path: "/",
    component: navigationVisiteur,
    meta: { type: "public" },
    children: [
      {
        path: "",
        name: "Index",
        component: Index,
      },
      {
        path: "specialistes",
        name: "Specialistes",
        component: Specialistes,
      },
      {
        path: "seconnecter",
        name: "SeConnecter",
        component: SeConnecter,
      },
      {
        path: "rendezvous",
        name: "rendezvous",
        component: rendezvous,
      },
    ],
  },
];

const privateRoutes = [
  {
    path: "/app",
    component: NavigationPML,
    meta: { requiresAuth: true },
    children: [
      {
        path: "GestionPatient",
        name: "GestionPatient",
        component: GestionPatient,
      },
      {
        path: "ajouterPatient",
        name: "FormulaireAjout",
        component: FormulaireAjout,
      },
      {
        path: "dashboardM",
        name: "dashboardM",
        component: DashboardM,
        meta: {
          requiresAuth: true,
          role: "M",
        },
      },
      {
        path: "dashboardS",
        name: "dashboardS",
        component: DashboardS,
        meta: {
          requiresAuth: true,
          role: "I",
        },
      },
      {
        path: "infosPatient/:id",
        name: "patient",
        component: PatientDetails,
      },
      {
        path: "agenda",
        name: "agenda",
        component: Agenda,
      },
      {
        path: "messagerie",
        name: "messagerie",
        component: Messagerie,
      },

    ],
  },
];

const routes = [...publicRoutes, ...privateRoutes];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

router.beforeEach((to) => {
  const token = localStorage.getItem("token");
  const userStore = useUserStore();

  if (to.meta.requiresAuth && !token) {
    return "/seconnecter";
  }

  if (to.meta.role && to.meta.role !== userStore.role) {
    return "/seconnecter";
  }

  return true;
});

export default router;