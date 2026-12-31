import { test, expect } from "@playwright/test";

const BASE_URL = "http://localhost:5173";

const TEST_USER = process.env.TEST_USER;
const TEST_PASSWORD = process.env.TEST_PASSWORD;
const TEST_PATIENT_ID = process.env.TEST_PATIENT_ID;

test.describe("Ajout d'une note", () => {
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

    // Ouvre le panneau des notes
    await page.getByRole("button", { name: /Notes/i }).click();

    // Ouvre le formulaire
    await page.locator(".sp-add-btn").click();

    await expect(
      page.getByPlaceholder("Saisir la note...")
    ).toBeVisible();
  });

  test("affiche une erreur si le formulaire est vide", async ({ page }) => {
    await page.getByRole("button", {
      name: "Ajouter la note",
    }).click();

    await expect(page.locator(".error-banner")).toContainText(
      "Veuillez saisir le contenu de la note"
    );
  });

  test("ajoute une note", async ({ page }) => {
    await page
      .getByPlaceholder("Titre de la note...")
      .fill("Observation");

    await page
      .getByPlaceholder("Saisir la note...")
      .fill("Patient peut présenter des troubles de la parole.");

    await page.getByRole("button", {
      name: "Ajouter la note",
    }).click();

    await expect(page.locator(".success-banner")).toBeVisible();
    await expect(page.locator(".success-banner")).toContainText(
      "Dossier patient mis à jour avec succès."
    );
  });
});
