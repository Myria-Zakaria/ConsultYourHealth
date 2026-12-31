<script setup lang="ts">
import { ref, nextTick } from "vue";

const conversations = [
  {
    id: 1,
    nom: "Dr. Julien Marceau",
    role: "Cardiologue",
    initiales: "JM",
    dernierMessage: "Le compte rendu est disponible.",
    heure: "09:45",
    statut: "En ligne",
    urgent: false,
    couleur: { bg: "#E6F1FB", color: "#0C447C" },
  },
  {
    id: 2,
    nom: "Secrétariat",
    role: "Accueil médical",
    initiales: "SC",
    dernierMessage: "Un patient attend une confirmation.",
    heure: "10:20",
    statut: "En ligne",
    urgent: true,
    couleur: { bg: "#FAEEDA", color: "#633806" },
  },
  {
    id: 3,
    nom: "Dr. Laura Besson",
    role: "Dermatologue",
    initiales: "LB",
    dernierMessage: "Pouvez-vous vérifier le dossier ?",
    heure: "11:05",
    statut: "Absent",
    urgent: false,
    couleur: { bg: "#E1F5EE", color: "#085041" },
  },
];

const activeConversation = ref(conversations[0]);
const messagesRef = ref<HTMLElement | null>(null);

const messages = ref([
  { type: "received", texte: "Bonjour, le patient Jean Dupont est arrivé ?", heure: "09:38" },
  { type: "sent", texte: "Oui, il est en salle d'attente. Son dossier est prêt.", heure: "09:40" },
  { type: "received", texte: "Parfait, je le prends dans quelques minutes.", heure: "09:45" },
]);

const nouveauMessage = ref("");

function choisirConversation(conversation: any) {
  activeConversation.value = conversation;
}

async function envoyerMessage() {
  if (!nouveauMessage.value.trim()) return;
  messages.value.push({
    type: "sent",
    texte: nouveauMessage.value.trim(),
    heure: new Date().toLocaleTimeString("fr-FR", { hour: "2-digit", minute: "2-digit" }),
  });
  nouveauMessage.value = "";
  await nextTick();
  if (messagesRef.value) {
    messagesRef.value.scrollTop = messagesRef.value.scrollHeight;
  }
}

function handleKey(e: KeyboardEvent) {
  if (e.key === "Enter" && !e.shiftKey) {
    e.preventDefault();
    envoyerMessage();
  }
}
</script>

<template>
  <section class="ms-page">
    <div class="ms-layout">

      <!-- Sidebar conversations -->
      <aside class="ms-sidebar">
        <div class="ms-search-wrap">
          <svg class="ms-search-icon" width="14" height="14" viewBox="0 0 16 16" fill="none" aria-hidden="true">
            <circle cx="6.5" cy="6.5" r="5" stroke="currentColor" stroke-width="1.4"/>
            <path d="M10.5 10.5L14 14" stroke="currentColor" stroke-width="1.4" stroke-linecap="round"/>
          </svg>
          <input type="text" placeholder="Rechercher…" />
        </div>

        <div class="ms-section-label">Conversations</div>

        <button
          v-for="conv in conversations"
          :key="conv.id"
          class="ms-conv"
          :class="{ active: activeConversation.id === conv.id }"
          @click="choisirConversation(conv)"
        >
          <div class="ms-avatar" :style="{ background: conv.couleur.bg, color: conv.couleur.color }">
            {{ conv.initiales }}
          </div>

          <div class="ms-conv-body">
            <div class="ms-conv-top">
              <strong class="ms-conv-name">{{ conv.nom }}</strong>
              <span class="ms-conv-time">{{ conv.heure }}</span>
            </div>
            <span class="ms-conv-role">{{ conv.role }}</span>
            <p class="ms-conv-preview">{{ conv.dernierMessage }}</p>
          </div>

          <span v-if="conv.urgent" class="ms-urgent-dot" aria-label="Urgent"></span>
        </button>
      </aside>

      <!-- Zone de chat -->
      <section class="ms-chat">

        <!-- En-tête chat -->
        <header class="ms-chat-header">
          <div class="ms-chat-user">
            <div class="ms-avatar large"
              :style="{ background: activeConversation.couleur.bg, color: activeConversation.couleur.color }">
              {{ activeConversation.initiales }}
            </div>
            <div>
              <h2 class="ms-chat-name">{{ activeConversation.nom }}</h2>
              <p class="ms-chat-role">{{ activeConversation.role }}</p>
            </div>
          </div>
          <div class="ms-status-wrap">
            <span class="ms-status-dot" :class="{ online: activeConversation.statut === 'En ligne' }"></span>
            <span class="ms-status-label">{{ activeConversation.statut }}</span>
          </div>
        </header>

        <!-- Messages -->
        <div class="ms-messages" ref="messagesRef">
          <div class="ms-date-separator">Aujourd'hui</div>

          <div
            v-for="(msg, i) in messages"
            :key="i"
            class="ms-msg-wrap"
            :class="msg.type"
          >
            <div v-if="msg.type === 'received'" class="ms-msg-avatar"
              :style="{ background: activeConversation.couleur.bg, color: activeConversation.couleur.color }">
              {{ activeConversation.initiales }}
            </div>
            <div class="ms-bubble-col">
              <div class="ms-bubble" :class="msg.type">{{ msg.texte }}</div>
              <span class="ms-msg-time">{{ msg.heure }}</span>
            </div>
          </div>
        </div>

        <!-- Saisie -->
        <div class="ms-compose">
          <textarea
            v-model="nouveauMessage"
            placeholder="Écrire un message… (Entrée pour envoyer)"
            rows="2"
            @keydown="handleKey"
          ></textarea>
          <button class="ms-send-btn" @click="envoyerMessage" aria-label="Envoyer">
            <svg width="18" height="18" viewBox="0 0 16 16" fill="none">
              <path d="M14 2L2 7l5 2 2 5 5-12z" stroke="currentColor" stroke-width="1.5" stroke-linejoin="round"/>
            </svg>
          </button>
        </div>

      </section>
    </div>
  </section>
</template>
