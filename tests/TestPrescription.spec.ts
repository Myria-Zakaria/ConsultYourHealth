import { test, expect } from "@playwright/test";

const BASE_URL = "http://localhost:5173";

const TEST_USER = process.env.TEST_USER;
const TEST_PASSWORD = process.env.TEST_PASSWORD;
const TEST_PATIENT_ID = process.env.TEST_PATIENT_ID;

test.describe("Ajout d'une prescription", () => {
  test.beforeEach(async ({ page }) => {
    test.skip(
      !TEST_USER || !TEST_PASSWORD || !TEST_PATIENT_ID,
      "Variables de test non configurées"
    );

    await page.goto(`${BASE_URL}/seconnecter`);

    await page.getByPlaceholder("Email ou identifiant").fill(TEST_USER!);
    await page.getByPlaceholder("Mot de passe").fill(TEST_PASSWORD!);

    await page.getByRole("button", { name: "Se connecter" }).click();

    await expect(page).toHaveURL(`${BASE_URL}/app/dashboardM`);

    await page.goto(`${BASE_URL}/app/infosPatient/${TEST_PATIENT_ID}`);

    // Ouvre le panneau prescriptions
    await page.getByRole("button", { name: /Prescriptions/i }).click();

    // Ouvre le formulaire avec le bouton "+"
    await page.locator(".sp-add-btn").click();

    await expect(
      page.getByPlaceholder("Nom du médicament")
    ).toBeVisible();
  });

  test("affiche une erreur si le formulaire est vide", async ({ page }) => {
    await page.getByRole("button", { name: "Ajouter" }).click();

    await expect(page.locator(".error-banner")).toBeVisible();
    await expect(page.locator(".error-banner")).toContainText(
      "Veuillez remplir tous les champs obligatoires"
    );
  });

  test("ajoute une prescription", async ({ page }) => {
    await page.getByPlaceholder("Nom du médicament").fill("Doliprane");
    await page.getByPlaceholder("ex : 500").fill("500");
    await page.getByPlaceholder("ex : 7").fill("5");

    await page
      .getByPlaceholder("Posologie, remarques...")
      .fill("Prendre matin et soir");

    await page.getByRole("button", { name: "Ajouter" }).click();

    await expect(page.locator(".success-banner")).toBeVisible();
    await expect(page.locator(".success-banner")).toContainText(
      "Dossier patient mis à jour avec succès."
    );
  });

  test("refuse un dosage contenant des lettres", async ({ page }) => {
    await page.getByPlaceholder("Nom du médicament").fill("Doliprane");
    await page.getByPlaceholder("ex : 500").fill("abc");
    await page.getByPlaceholder("ex : 7").fill("5");

    await page.getByRole("button", { name: "Ajouter" }).click();

    await expect(page.locator(".error-banner")).toBeVisible();
    await expect(page.locator(".error-banner")).toContainText(
      "Le dosage ne doit contenir que des chiffres."
    );
  });
});