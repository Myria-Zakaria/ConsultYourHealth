<script setup lang="ts">
const stats = [
  { chiffre: "50+", label: "Médecins certifiés" },
  { chiffre: "24/7", label: "Disponibilité" },
  { chiffre: "98%", label: "Satisfaction" },
  { chiffre: "10+", label: "Années d'expérience" },
];
</script>

<template>
  <div class="bv">

    <section class="bv-hero">
      <div class="bv-hero-decor" aria-hidden="true"></div>
      <div class="wrap bv-hero-inner">
        <div class="bv-hero-content">
          <div class="bv-hero-text">
            <h1 class="bv-title">
              Bienvenue chez <span class="bv-title-hl">ConsultYourHealth</span>
            </h1>
            <p class="bv-desc">
            Votre santé et votre bien-être sont au cœur de notre attention, dans un cabinet où l'écoute et la bienveillance guident chaque consultation.
            </p>
          </div>
          <div class="bv-hero-stats-aside">
            <div class="bv-hero-stat-aside" v-for="s in stats" :key="s.label">
              <strong>{{ s.chiffre }}</strong>
              <span>{{ s.label }}</span>
            </div>
          </div>
        </div>
      </div>
    </section>

    <section class="bv-welcome">
      <div class="wrap bv-welcome-grid">
        <div class="bv-welcome-left">
           <h2>Un espace dédié à votre <span class="bv-accent-text">bien-être</span></h2>
          <p>
            <strong>ConsultYourHealth</strong> est un cabinet médical où chaque patient est unique. Nous sommes heureux de vous accueillir dans un espace conçu pour votre santé et votre bien-être. Notre mission est de faciliter votre parcours de soins, de la prévention à l'accompagnement personnalisé.
          </p>
        </div>
        <div class="bv-welcome-image">
          <img src="../assets/bienvenue.png" alt="Bienvenue chez ConsultYourHealth" />
        </div>
      </div>
    </section>

  </div>
</template>
