<template>
  <footer class="footer">
    <div class="footer-inner">
      <div class="footer-grid">
        <div class="footer-col footer-col--brand">
          <div class="footer-logo">
            <svg width="20" height="20" viewBox="0 0 20 20" fill="none" aria-hidden="true">
              <path d="M10 2a8 8 0 100 16A8 8 0 0010 2z" stroke="currentColor" stroke-width="1.4"/>
              <path d="M10 6v4l3 2" stroke="currentColor" stroke-width="1.4" stroke-linecap="round" stroke-linejoin="round"/>
            </svg>
            ConsultYourHealth
          </div>
          <p class="footer-tagline">Soins, confiance et innovation.</p>
          <div class="footer-contacts">
            <a class="footer-contact-item" href="https://maps.google.com" target="_blank" rel="noopener">
              <svg width="13" height="13" viewBox="0 0 16 16" fill="none" aria-hidden="true"><path d="M8 1a5 5 0 00-5 5c0 3.5 5 9 5 9s5-5.5 5-9a5 5 0 00-5-5zm0 7a2 2 0 110-4 2 2 0 010 4z" stroke="currentColor" stroke-width="1.3"/></svg>
              12 rue du Chemin Vert, 75011 Paris
            </a>
            <a class="footer-contact-item" href="tel:+33145236789">
              <svg width="13" height="13" viewBox="0 0 16 16" fill="none" aria-hidden="true"><path d="M3 2h3l1.5 3.5-1.5 1a8 8 0 004.5 4.5l1-1.5L15 11v3a1 1 0 01-1 1C6.3 15 1 9.7 1 3a1 1 0 011-1z" stroke="currentColor" stroke-width="1.3"/></svg>
              +33 1 45 23 67 89
            </a>
            <a class="footer-contact-item" href="mailto:accueil@consultyourhealth.fr">
              <svg width="13" height="13" viewBox="0 0 16 16" fill="none" aria-hidden="true"><rect x="1" y="3" width="14" height="10" rx="1.5" stroke="currentColor" stroke-width="1.3"/><path d="M1 5l7 5 7-5" stroke="currentColor" stroke-width="1.3"/></svg>
              accueil@consultyourhealth.fr
            </a>
          </div>
          <div class="footer-social">
            <a href="#" aria-label="Facebook">
              <svg width="16" height="16" viewBox="0 0 24 24" fill="none" aria-hidden="true"><path d="M14 9h3V5.5h-3c-2.2 0-4 1.8-4 4V12H8v3.5h2V22h3.5v-6.5H16l.5-3.5h-3v-2c0-.6.4-1 1-1z" fill="currentColor"/></svg>
            </a>
            <a href="#" aria-label="Instagram">
              <svg width="16" height="16" viewBox="0 0 24 24" fill="none" aria-hidden="true"><rect x="3" y="3" width="18" height="18" rx="5" stroke="currentColor" stroke-width="1.6"/><circle cx="12" cy="12" r="4.2" stroke="currentColor" stroke-width="1.6"/><circle cx="17.3" cy="6.7" r="1.1" fill="currentColor"/></svg>
            </a>
            <a href="#" aria-label="LinkedIn">
              <svg width="16" height="16" viewBox="0 0 24 24" fill="none" aria-hidden="true"><rect x="3" y="3" width="18" height="18" rx="4" stroke="currentColor" stroke-width="1.6"/><path d="M8 10v7M8 7.2v.1" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/><path d="M12 17v-4c0-1.5 1-2.6 2.5-2.6S17 11.5 17 13v4" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round"/></svg>
            </a>
          </div>
        </div>

        <div class="footer-col">
          <h4 class="footer-col-title">Navigation</h4>
          <nav class="footer-links">
            <router-link to="/">Accueil</router-link>
            <router-link to="/">Qui sommes-nous ?</router-link>
            <router-link to="/specialistes">Nos spécialistes</router-link>
            <router-link to="/rendezvous">Prendre rendez-vous</router-link>
            <router-link to="/seconnecter">Se connecter</router-link>
          </nav>
        </div>

        <div class="footer-col">
          <h4 class="footer-col-title">Horaires d'accueil</h4>
          <div class="footer-hours">
            <div class="footer-hours-row">
              <span>Lun - Ven</span>
              <span>08h00 - 19h00</span>
            </div>
            <div class="footer-hours-row">
              <span>Samedi</span>
              <span>09h00 - 13h00</span>
            </div>
            <div class="footer-hours-row footer-hours-row--closed">
              <span>Dimanche</span>
              <span>Fermé</span>
            </div>
          </div>

        </div>
      </div>

      <div class="footer-bottom">
        <span>© 2026 ConsultYourHealth - Tous droits réservés.</span>
        <div class="footer-bottom-links">
          <a href="#">Mentions légales</a>
          <a href="#">Politique de confidentialité</a>
        </div>
      </div>
    </div>
  </footer>
</template>
