import { defineConfig } from '@playwright/test';

export default defineConfig({
  webServer: {
    command: 'npm --prefix frontend run dev',
    url: 'http://localhost:5173',
    reuseExistingServer: !process.env.CI,
  },
  use: {
    launchOptions: {
      slowMo: 1000,
    },
    baseURL: 'http://localhost:5173',
  },
});