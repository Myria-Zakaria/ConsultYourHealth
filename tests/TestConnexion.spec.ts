import { test, expect } from '@playwright/test';

const BASE_URL = 'http://localhost:5173';
const LOGIN_URL = `${BASE_URL}/seconnecter`;

const TEST_USER = process.env.TEST_USER;
const TEST_PASSWORD = process.env.TEST_PASSWORD;

test.describe('Page de connexion', () => {

  test.beforeEach(async ({ page }) => {
    await page.goto(LOGIN_URL);
  });

  test('affiche une erreur si les champs sont vides', async ({ page }) => {
    await page.getByRole('button', { name: 'Se connecter' }).click();

    const error = page.locator('.error');
    await expect(error).toBeVisible();
    await expect(error).toContainText('Veuillez remplir tous les champs obligatoires');
  });

  test('affiche une erreur si un seul champ est rempli', async ({ page }) => {
    await page.getByPlaceholder('Email ou identifiant').fill('identifiant-inexistant');
    await page.getByRole('button', { name: 'Se connecter' }).click();

    const error = page.locator('.error');
    await expect(error).toBeVisible();
    await expect(error).toContainText('Veuillez remplir tous les champs obligatoires');
    await expect(page).toHaveURL(LOGIN_URL);
  });

  test('affiche une erreur avec un mauvais mot de passe', async ({ page }) => {
    await page.getByPlaceholder('Email ou identifiant').fill('identifiant-inexistant');
    await page.getByPlaceholder('Mot de passe').fill('mauvais_mdp');
    await page.getByRole('button', { name: 'Se connecter' }).click();

    const error = page.locator('.error');
    await expect(error).toBeVisible();
    await expect(error).toContainText('Identifiant ou mot de passe incorrect');
    await expect(page).toHaveURL(LOGIN_URL);
  });

  test('redirige vers le dashboard après connexion', async ({ page }) => {
    test.skip(!TEST_USER || !TEST_PASSWORD, 'Variables de test non configurées');

    await page.getByPlaceholder('Email ou identifiant').fill(TEST_USER!);
    await page.getByPlaceholder('Mot de passe').fill(TEST_PASSWORD!);
    await page.getByRole('button', { name: 'Se connecter' }).click();

    await expect(page).toHaveURL(`${BASE_URL}/app/dashboardM`);
  });

  test('redirige vers la page de connexion lors de la déconnexion', async ({ page }) => {
    test.skip(!TEST_USER || !TEST_PASSWORD, 'Variables de test non configurées');

    await page.getByPlaceholder('Email ou identifiant').fill(TEST_USER!);
    await page.getByPlaceholder('Mot de passe').fill(TEST_PASSWORD!);
    await page.getByRole('button', { name: 'Se connecter' }).click();

    await page.getByRole('button', { name: 'Déconnexion' }).click();

    await expect(page).toHaveURL(LOGIN_URL);
  });

});