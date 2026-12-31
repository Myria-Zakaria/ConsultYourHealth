import { test, expect } from "@playwright/test";

const BASE_URL = "http://localhost:5173";

test.describe("Pages publiques - affichage et navigation", () => {

  test("la page d'accueil affiche la bannière et le footer", async ({ page }) => {
    await page.goto(`${BASE_URL}/`);

    await expect(page.locator(".bv-hero")).toBeVisible();
    await expect(page.locator("h1")).toContainText("ConsultYourHealth");
    await expect(page.locator(".footer")).toBeVisible();
  });

  test("navigue vers la page spécialistes depuis le menu", async ({ page }) => {
    await page.goto(`${BASE_URL}/`);

    await page.locator(".nav-links").getByRole("link", { name: "Nos spécialistes" }).click();

    await expect(page).toHaveURL(`${BASE_URL}/specialistes`);
    await expect(page.locator(".sp-hero")).toBeVisible();
    await expect(page.locator("h1")).toContainText("spécialiste");
  });

  test("navigue vers la page rendez-vous depuis le menu", async ({ page }) => {
    await page.goto(`${BASE_URL}/`);

    await page.locator(".nav-links").getByRole("link", { name: "Prendre rendez-vous" }).click();

    await expect(page).toHaveURL(`${BASE_URL}/rendezvous`);
    await expect(page.locator(".rdv-hero")).toBeVisible();
    await expect(page.locator("h1")).toContainText("consultation");
  });

  test("navigue vers la page de connexion depuis le menu", async ({ page }) => {
    await page.goto(`${BASE_URL}/`);

    await page.locator(".nav-login").click();

    await expect(page).toHaveURL(`${BASE_URL}/seconnecter`);
    await expect(page.getByRole("heading", { name: "Connexion" })).toBeVisible();
  });

  test("le lien du logo ramène à l'accueil", async ({ page }) => {
    await page.goto(`${BASE_URL}/specialistes`);

    await page.locator(".masthead-logo").click();

    await expect(page).toHaveURL(`${BASE_URL}/`);
  });

  test.describe("Rendez-vous : formulaire de réservation", () => {
    test("les champs obligatoires du formulaire sont visibles", async ({ page }) => {
      await page.goto(`${BASE_URL}/rendezvous`);
      await page.locator("#reservation").scrollIntoViewIfNeeded();

      await expect(page.locator("#reservation")).toBeVisible();
    });
  });

  test.describe("Spécialistes : annuaire", () => {
    test("affiche soit des praticiens, soit un message d'absence de résultat", async ({ page }) => {
      await page.goto(`${BASE_URL}/specialistes`);

      const cartes = page.locator(".sp-card");
      const messageVide = page.locator(".sp-no-result");

      await expect(cartes.first().or(messageVide)).toBeVisible({ timeout: 10000 });
    });
  });

});
