// tests/TestAjoutPatient.spec.ts
import { test, expect } from '@playwright/test';
const BASE_URL = "http://localhost:5173";

const TEST_USER = process.env.TEST_USER;
const TEST_PASSWORD = process.env.TEST_PASSWORD;


test.describe("Formulaire d'ajout de patient", () => {

  test.beforeEach(async ({ page }) => {
    test.skip(!TEST_USER || !TEST_PASSWORD, 'Variables de test non configurées');

    // Connexion
    await page.goto(`${BASE_URL}/seconnecter`);
    await page.getByPlaceholder('Email ou identifiant').fill(TEST_USER!);
    await page.getByPlaceholder('Mot de passe').fill(TEST_PASSWORD!);
    await page.getByRole('button', { name: 'Se connecter' }).click();
    await expect(page).toHaveURL(`${BASE_URL}/app/dashboardM`);

    // Navigation vers le formulaire
    await page.goto(`${BASE_URL}/app/ajouterPatient`);
    await page.waitForSelector('form', { timeout: 10000 });
  });


  //   Test 1 : champs vides
  test('affiche une erreur si le formulaire est soumis vide', async ({ page }) => {
    await page.getByRole('button', { name: '✓ Valider' }).click();

    const error = page.locator('.error-message');
    await expect(error).toBeVisible();
    await expect(error).toContainText('Veuillez remplir tous les champs obligatoires');
  });

  //   Test 2 : soumission réussie champs obligatoires uniquement
  test('affiche le panneau succès après soumission valide', async ({ page }) => {
     await page.locator('#nom').fill('Dupont');
    await page.locator('#prenom').fill('Marie');
    await page.locator('#naissance').fill('1990-05-15');
    await page.locator('#sexe').selectOption('F');
    await page.locator('#telephone').fill('0612345678');
    await page.locator('#email').fill('marie.dupont@mail.fr');
    await page.locator('#adresse').fill('12 rue de la Paix');
    await page.locator('#code_postale').fill('75001');
    await page.locator('#ville').fill('Paris');
    await page.locator('#groupeSanguin').selectOption('A+');

     await page.locator('#operations').fill('Appendicectomie');
    await page.locator('#allergie_a').fill('Aucune');
    await page.locator('#allergie_m').fill('Pénicilline');
    await page.locator('#suivi_traitement').fill('Aucun');
    await page.locator('#maladie_genetique').fill('Diabète');

    await page.getByRole('button', { name: '✓ Valider' }).click();

    await expect(page.locator('.success-panel')).toBeVisible();
    await expect(page.locator('.success-panel')).toContainText('Patient ajouté avec succès');
  });

  //   Test 3 : soumission réussie avec tous les champs remplis
  test('affiche le panneau succès avec tous les champs remplis', async ({ page }) => {
    await page.locator('#nom').fill('Zakaria');
    await page.locator('#prenom').fill('Linda');
    await page.locator('#naissance').fill('1995-06-20');
    await page.locator('#sexe').selectOption('F');
    await page.locator('#telephone').fill('0612345678');
    await page.locator('#email').fill('lili.zak@mail.fr');
    await page.locator('#adresse').fill('1 rue de la Paix');
    await page.locator('#code_postale').fill('31527');
    await page.locator('#ville').fill('Djibouti');
    await page.locator('#groupeSanguin').selectOption('A+');

     await page.locator('#operations').fill('Aucune');
    await page.locator('#allergie_a').fill('Aucune');
    await page.locator('#allergie_m').fill('Aucune');
    await page.locator('#suivi_traitement').fill('Aucun');
    await page.locator('#maladie_genetique').fill('Aucune');

     await page.locator('#contact_nom').fill('Zakaria');
    await page.locator('#contact_prenom').fill('Sabrina');
    await page.locator('#contact_telephone').fill('07654567');
    await page.locator('#contact_email').fill('sab@gmail.com');
    await page.locator('#contact_adresse').fill('Djibouti');

    await page.getByRole('button', { name: '✓ Valider' }).click();

    await expect(page.locator('.success-panel')).toBeVisible();
    await expect(page.locator('.success-panel')).toContainText('Patient ajouté avec succès');
  });

//   Prénom avec des chiffres
test('refuse un prénom contenant des chiffres', async ({ page }) => {
  await page.locator('#nom').fill('Dupont');
  await page.locator('#prenom').fill('12234');
  await page.locator('#naissance').fill('1990-05-15');
  await page.locator('#sexe').selectOption('F');
  await page.locator('#telephone').fill('0612345678');
  await page.locator('#email').fill('marie.dupont@mail.fr');
  await page.locator('#adresse').fill('12 rue de la Paix');
  await page.locator('#code_postale').fill('75001');
  await page.locator('#ville').fill('Paris');
  await page.locator('#groupeSanguin').selectOption('A+');
  await page.locator('#operations').fill('Aucune');
  await page.locator('#allergie_a').fill('Aucune');
  await page.locator('#allergie_m').fill('Aucune');
  await page.locator('#suivi_traitement').fill('Aucun');
  await page.locator('#maladie_genetique').fill('Aucune');

  await page.getByRole('button', { name: '✓ Valider' }).click();

  const error = page.locator('.error-message');
  await expect(error).toBeVisible();
  await expect(error).toContainText('Le prénom du patient ne doit contenir que des lettres.');
  await expect(page.locator('.success-panel')).not.toBeVisible();
});

//   Téléphone avec des lettres
test('refuse un téléphone contenant des lettres', async ({ page }) => {
  await page.locator('#nom').fill('Dupont');
  await page.locator('#prenom').fill('Marie');
  await page.locator('#naissance').fill('1990-05-15');
  await page.locator('#sexe').selectOption('F');
  await page.locator('#telephone').fill('abcdefgh');
  await page.locator('#email').fill('marie.dupont@mail.fr');
  await page.locator('#adresse').fill('12 rue de la Paix');
  await page.locator('#code_postale').fill('75001');
  await page.locator('#ville').fill('Paris');
  await page.locator('#groupeSanguin').selectOption('A+');
  await page.locator('#operations').fill('Aucune');
  await page.locator('#allergie_a').fill('Aucune');
  await page.locator('#allergie_m').fill('Aucune');
  await page.locator('#suivi_traitement').fill('Aucun');
  await page.locator('#maladie_genetique').fill('Aucune');

  await page.getByRole('button', { name: '✓ Valider' }).click();

  const error = page.locator('.error-message');
  await expect(error).toBeVisible();
  await expect(error).toContainText('Le numéro de téléphone du patient est invalide.');
  await expect(page.locator('.success-panel')).not.toBeVisible();
});


});