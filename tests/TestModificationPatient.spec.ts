import { test, expect } from "@playwright/test";

const BASE_URL = "http://localhost:5173";

const TEST_USER = process.env.TEST_USER;
const TEST_PASSWORD = process.env.TEST_PASSWORD;
const TEST_PATIENT_ID = process.env.TEST_PATIENT_ID;

test.describe("Modification patient", () => {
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

    await expect(page.getByText("Informations personnelles")).toBeVisible();
  });

  test("modifie les informations personnelles du patient", async ({ page }) => {
    await page
      .locator("article.info-card")
      .filter({ hasText: "Informations personnelles" })
      .getByRole("button", { name: "Modifier" })
      .click();

    await expect(
      page
        .locator(".side-panel-header")
        .getByRole("heading", { name: "Informations personnelles" })
    ).toBeVisible();

    await page.locator('input[type="text"]').nth(0).fill("Dupont");
    await page.locator('input[type="text"]').nth(1).fill("Jean");
    await page.locator('input[type="date"]').fill("2000-01-01");
    await page.locator("select").selectOption("M");
    await page.locator('input[type="tel"]').fill("0612345678");
    await page.locator('input[type="email"]').fill("jean.dupont@test.fr");
    await page.locator('input[type="text"]').nth(2).fill("10 rue de Paris");
    await page.locator('input[type="text"]').nth(3).fill("A+");

    await page.getByRole("button", { name: "Sauvegarder" }).click();

    await expect(
      page.getByText("Dossier patient mis à jour avec succès.")
    ).toBeVisible();
  });
});