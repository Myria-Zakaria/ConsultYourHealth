<script setup lang="ts">
import { ref , onMounted} from "vue";
import { useRouter } from "vue-router";
import api from "../../api/axios";

const router = useRouter();

const rendezVous = [
  { patient: "Jean Dupont", sujet: "Consultation générale", heure: "09:00" },
  { patient: "Marie Martin", sujet: "Suivi traitement", heure: "10:30" },
  { patient: "Pierre Durand", sujet: "Urgence", heure: "14:00" },
];

const showAjouterNote = ref(false);
const showPlanifierRdv = ref(false);

const getInitials = (name: string) =>
  name.split(" ").map(n => n[0]).join("").toUpperCase();

const getTagClass = (sujet: string) => {
  if (sujet === "Urgence") return "dash-rdv-tag tag-urgent";
  if (sujet === "Vaccination") return "dash-rdv-tag tag-green";
  return "dash-rdv-tag";
};



const isLoading = ref(true);
const error = ref<string | null>(null);

interface RDVApi {
  prenomPatient: string;
  nomPatient: string;
  rDVdate: string;
  rDVheure: string;
  idPatient: number;
  rDVetat: string;
  rDVmotif: string;
}

const totalPatient = ref(0);
const totalRDV = ref(0);
const listeRDV = ref<RDVApi[]>([]);


async function getTotalPatients() {
  const token = localStorage.getItem("token");

  if (!token) {
    router.push("/seconnecter");
    return;
  }

  isLoading.value = true;
  error.value = null;

  try {
    const  [reponseTotalPatients, reponseTotalRDV] = await Promise.all([
        api.get(`/totalPatients`, {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }),
        api.get(`/totalRDV`, {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }),
      ]);


    if (reponseTotalPatients.status === 401 || reponseTotalRDV.status === 401) {
      localStorage.removeItem("token");
      router.push("/seconnecter");
      return;
    }

    if (!reponseTotalPatients.data) throw new Error(`Erreur ${reponseTotalPatients.status}`);
    if (!reponseTotalRDV.data) throw new Error(`Erreur ${reponseTotalRDV.status}`);

    totalPatient.value = reponseTotalPatients.data;
    totalRDV.value = reponseTotalRDV.data;
   } catch (err) {
    error.value = "Impossible de charger le nombre total de patients";
    console.error(err);
  } finally {
    isLoading.value = false;
  }
}



async function getListeRDV() {
  const token = localStorage.getItem("token");

  if (!token) {
    router.push("/seconnecter");
    return;
  }

  isLoading.value = true;
  error.value = null;


   try {
    const reponse = await api.get("/listeRDV", {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });
  if (reponse.status === 401    ) {
      localStorage.removeItem("token");
      router.push("/seconnecter");
      return;
    }

    if (!reponse.data) throw new Error(`Erreur ${reponse.status}`);

     console.log(listeRDV.value);
    listeRDV.value = reponse.data;
  } catch (error) {
    console.error("Erreur récupération rendez-vous", error);
  }

}



onMounted(() => {
  getTotalPatients();
  getListeRDV();
  });
</script>

<template>
   <div class="dashboard-private-page">

    <!-- Cartes statistiques -->
    <div class="dashboard-private-stats">
      <div class="dashboard-private-stat-card stat-blue">
        <div class="dashboard-private-stat-icon stat-icon-blue">👥</div>
        <div class="dashboard-private-stat-body">
          <span class="dashboard-private-stat-label">Total patients</span>
          <span class="dashboard-private-stat-value">{{ totalPatient || "-" }}</span>
         </div>
      </div>



      <div class="dashboard-private-stat-card stat-orange">
        <div class="dashboard-private-stat-icon stat-icon-orange">⏰</div>
        <div class="dashboard-private-stat-body">
          <span class="dashboard-private-stat-label">RDV aujourd'hui</span>
          <span class="dashboard-private-stat-value">{{ totalRDV || "-" }}</span>
         </div>
      </div>
    </div>

    <!-- Grille principale -->
    <div class="dashboard-private-grid">

      <!-- Colonne gauche -->
      <div class="dashboard-private-col">


        <!-- RDV à venir -->
        <div class="dashboard-private-card">
          <div class="dashboard-private-card-header">
            <h3>Prochains rendez-vous</h3>
            <span class="dashboard-private-badge secondary">{{ rendezVous.length }}</span>
          </div>

          <div class="dashboard-private-rdv-list">
            <div v-for="rdv in rendezVous" :key="rdv.heure" class="dashboard-private-rdv-item">
              <div class="dash-rdv-avatar">{{ getInitials(rdv.patient) }}</div>
              <div class="dashboard-private-rdv-time">{{ rdv.heure }}</div>
              <div class="dashboard-private-rdv-info">
                <div class="dashboard-private-rdv-patient">{{ rdv.patient }}</div>
                <span :class="getTagClass(rdv.sujet)">{{ rdv.sujet }}</span>
              </div>
            <!--  <button class="dashboard-private-rdv-btn">Voir</button> -->
            </div>
          </div>

          <div class="dashboard-private-card-footer">
            <a href="/rdv" class="dashboard-private-link">Voir tous les rendez-vous →</a>
          </div>
        </div>

      </div>

      <!-- Colonne droite -->
      <div class="dashboard-private-col">
        <!-- Activité récente -->
        <div class="dashboard-private-card">
          <div class="dashboard-private-card-header">
            <h3>Activité récente</h3>
          </div>
          <div class="dash-activity-list">
            <div class="dash-activity-item">
              <div class="dash-activity-dot dot-green"></div>
              <div class="dash-activity-content">
                <span class="dash-activity-text">Dossier <strong>Marie Martin</strong> mis à jour</span>
                <span class="dash-activity-time">Il y a 12 min</span>
              </div>
            </div>
            <div class="dash-activity-item">
              <div class="dash-activity-dot dot-blue"></div>
              <div class="dash-activity-content">
                <span class="dash-activity-text">Ordonnance émise pour <strong>Jean Dupont</strong></span>
                <span class="dash-activity-time">Il y a 1h</span>
              </div>
            </div>
            <div class="dash-activity-item">
              <div class="dash-activity-dot dot-orange"></div>
              <div class="dash-activity-content">
                <span class="dash-activity-text">RDV annulé par <strong>Pierre Durand</strong></span>
                <span class="dash-activity-time">Il y a 2h</span>
              </div>
            </div>
            <div class="dash-activity-item">
              <div class="dash-activity-dot dot-blue"></div>
              <div class="dash-activity-content">
                <span class="dash-activity-text">Nouveau patient <strong>Lucas Petit</strong> inscrit</span>
                <span class="dash-activity-time">Il y a 3h</span>
              </div>
            </div>
          </div>
        </div>

      </div>
    </div>

    <!-- Modal : Ajouter une note -->
    <div v-if="showAjouterNote" class="dashboard-private-modal" @click.self="showAjouterNote = false">
      <div class="dashboard-private-modal-box">
        <div class="dashboard-private-modal-header">
          <h4>📝 Ajouter une note</h4>
          <button @click="showAjouterNote = false" class="dashboard-private-modal-close">✕</button>
        </div>
        <form @submit.prevent="showAjouterNote = false">
          <div class="dashboard-private-form-group">
            <label>Patient</label>
            <select>
              <option>Jean Dupont</option>
              <option>Marie Martin</option>
              <option>Pierre Durand</option>
              <option>Sophie Bernard</option>
            </select>
          </div>
          <div class="dashboard-private-form-group">
            <label>Note</label>
            <textarea rows="4" placeholder="Écrivez votre note ici..."></textarea>
          </div>
          <button type="submit" class="dashboard-private-submit-btn">Enregistrer</button>
        </form>
      </div>
    </div>

    <!-- Modal : Planifier un RDV -->
    <div v-if="showPlanifierRdv" class="dashboard-private-modal" @click.self="showPlanifierRdv = false">
      <div class="dashboard-private-modal-box">
        <div class="dashboard-private-modal-header">
          <h4>📅 Planifier un rendez-vous</h4>
          <button @click="showPlanifierRdv = false" class="dashboard-private-modal-close">✕</button>
        </div>
        <form @submit.prevent="showPlanifierRdv = false">
          <div class="dashboard-private-form-group">
            <label>Patient</label>
            <select>
              <option>Jean Dupont</option>
              <option>Marie Martin</option>
              <option>Pierre Durand</option>
              <option>Sophie Bernard</option>
            </select>
          </div>
          <div class="dashboard-private-form-row">
            <div class="dashboard-private-form-group">
              <label>Date</label>
              <input type="date" />
            </div>
            <div class="dashboard-private-form-group">
              <label>Heure</label>
              <input type="time" />
            </div>
          </div>
          <div class="dashboard-private-form-group">
            <label>Sujet</label>
            <input type="text" placeholder="Motif du rendez-vous" />
          </div>
          <button type="submit" class="dashboard-private-submit-btn">Planifier</button>
        </form>
      </div>
    </div>

  </div>
</template>
