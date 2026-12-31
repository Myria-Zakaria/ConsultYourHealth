<script setup lang="ts">
import { useScrollReveal } from "../composables/useScrollReveal";

const steps = [
  {
    year: "2024",
    titre: "Création de CyH",
    desc: "Une démarche centrée sur l'écoute active du patient.",
  },
  {
    year: "2025",
    titre: "Promotion de la santé",
    desc: "Renforcement de nos actions en prévention et bien-être.",
  },
  {
    year: "2026",
    titre: "Expansion nationale",
    desc: "Élargissement de notre couverture et de nos services de santé.",
  },
];

const engagements = [
  {
    annee: "2024",
    titre: "Praticiens certifiés",
    desc: "Diplômés et régulièrement évalués.",
  },
  {
    annee: "2025",
    titre: "Disponibilité 24/7",
    desc: "Prise de rendez-vous et accueil permanent.",
  },
  {
    annee: "2026",
    titre: "Programme sur mesure",
    desc: "Des parcours de santé individualisés.",
  },
  {
    annee: "2027",
    titre: "Accompagnement personnalisé",
    desc: "Un suivi sécurisant pour vous aider.",
  },
];

const temoignages = [
  {
    initiales: "SM",
    nom: "Sophie Martin",
    role: "Patiente en cardiologie",
    etoiles: 5,
    texte: "Grâce à cette plateforme, j'ai trouvé un cardiologue en moins de 24h. Le suivi est excellent et l'équipe très professionnelle.",
  },
  {
    initiales: "TD",
    nom: "Thomas Dubois",
    role: "Père de deux enfants",
    etoiles: 5,
    texte: "Mes enfants sont suivis par une pédiatre exceptionnelle. Les consultations sont toujours très complètes et rassurantes.",
  },
  {
    initiales: "ML",
    nom: "Marie Lefèvre",
    role: "Patiente en dermatologie",
    etoiles: 4,
    texte: "La prise de rendez-vous est simple et rapide. Les délais sont vraiment respectés et les praticiens sont à l'écoute.",
  },
  {
    initiales: "JB",
    nom: "Julien Bernard",
    role: "Patient en kinésithérapie",
    etoiles: 5,
    texte: "Après mon accident, j'ai été pris en charge très rapidement. Un accompagnement humain et compétent du début à la fin.",
  },
  {
    initiales: "AR",
    nom: "Amandine Roux",
    role: "Patiente en gynécologie",
    etoiles: 5,
    texte: "Un cabinet à l'écoute, des praticiennes bienveillantes et une plateforme vraiment simple à utiliser au quotidien.",
  },
  {
    initiales: "KH",
    nom: "Karim Haddad",
    role: "Patient en ophtalmologie",
    etoiles: 4,
    texte: "Rendez-vous obtenu en quelques clics et suivi impeccable. Je recommande vivement à mon entourage.",
  },
  {
    initiales: "JB",
    nom: "Julien Bernard",
    role: "Pharmacien associé",
    etoiles: 5,
    texte: "Une expérience qui a vraiment transformé mon parcours de soin.",
  },
  {
    initiales: "LP",
    nom: "Luis Pérez",
    role: "Pharmacien associé",
    etoiles: 5,
    texte: "L'accès à des services de qualité a changé ma vision de la santé.",
  },
  {
    initiales: "AR",
    nom: "Armandine Roux",
    role: "Pharmacien associé",
    etoiles: 5,
    texte: "Un médecin à l'écoute qui a su actualiser mon plan de santé.",
  },
];

const contacts = [
  {
    label: "Adresse",
    valeur: "12 rue du Chemin Vert, 75011 Paris",
    icone: "fa-solid fa-location-dot",
  },
  {
    label: "Téléphone",
    valeur: "+33 1 45 23 67 89",
    icone: "fa-solid fa-phone",
  },
  {
    label: "Email",
    valeur: "accueil@consultyourhealth.fr",
    icone: "fa-solid fa-envelope",
  },
  {
    label: "Horaires",
    valeur: "Lun-Ven 08h-19h · Sam 09h-13h",
    icone: "fa-solid fa-clock",
  },
];

useScrollReveal(".hs-timeline-compact-item");
useScrollReveal(".hs-engagement-compact-item");
useScrollReveal(".hs-contact-item");
</script>

<template>
  <section class="hs hs-timeline-engagement">
    <div class="wrap hs-steps-wrap">
      <h2 class="hs-section-title">
        Notre <span class="hs-light">parcours</span> et nos <span class="hs-light">engagements</span>
      </h2>

      <div class="hs-timeline-engagement-grid">
        <div class="hs-timeline-compact">
          <div v-for="step in steps" :key="step.year" class="hs-timeline-compact-item reveal">
            <span class="hs-year-badge">{{ step.year }}</span>
            <div class="hs-timeline-compact-content">
              <h4>{{ step.titre }}</h4>
              <p>{{ step.desc }}</p>
            </div>
          </div>
        </div>

        <div class="hs-engagement-compact">
          <div v-for="e in engagements" :key="e.titre" class="hs-engagement-compact-item reveal">
            <span class="hs-badge-pill">{{ e.annee }}</span>
            <h4>{{ e.titre }}</h4>
            <p>{{ e.desc }}</p>
          </div>
        </div>
      </div>
    </div>
  </section>

  <section class="hs-testimonials section-light">
    <div class="wrap hs-testimonials-wrap">
      <div class="hs-header-inner">
        <h2 class="hs-values-title">Ce que nos <span class="hs-light">patients</span> disent</h2>
      </div>
      <div class="hs-testimonials-grid">
        <div v-for="t in temoignages" :key="t.texte" class="hs-testimonial">
          <span class="hs-testimonial-quote" aria-hidden="true">❝</span>
          <div class="hs-testimonial-stars">
            <span v-for="n in 5" :key="n" :style="{ opacity: n <= t.etoiles ? 1 : 0.3 }">★</span>
          </div>
          <p class="hs-testimonial-text">"{{ t.texte }}"</p>
          <div class="hs-testimonial-who">
            <div class="hs-testimonial-initials">{{ t.initiales }}</div>
            <div>
              <strong>{{ t.nom }}</strong>
              <span>{{ t.role }}</span>
            </div>
          </div>
        </div>
      </div>
    </div>
  </section>

  <section class="hs-contact section-light">
    <div class="wrap hs-contact-inner">
      <div>
        <div class="hs-contact-list">
          <div v-for="c in contacts" :key="c.label" class="hs-contact-item reveal">
            <div class="hs-contact-icon">
              <i :class="c.icone" aria-hidden="true"></i>
            </div>
            <div>
              <span class="hs-contact-label">{{ c.label }}</span>
              <strong>{{ c.valeur }}</strong>
            </div>
          </div>
        </div>
      </div>
      <div class="hs-contact-map-col">
        <div class="hs-header-inner hs-header-inner--map">
          <h2 class="hs-values-title"><span class="hs-light">Vous nous trouverez</span></h2>
        </div>
        <div class="hs-contact-map">
        <iframe src="https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d5299.425720179927!2d-4.440907705746577!3d48.38525190992852!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x4816b98c49272ae3%3A0x85a18978433fb1c0!2sID3I!5e0!3m2!1sfr!2sfr!4v1783332011741!5m2!1sfr!2sfr" width="600" height="450" style="border:0;" loading="lazy" referrerpolicy="strict-origin-when-cross-origin"></iframe>
        </div>
      </div>
    </div>
  </section>

 </template>
