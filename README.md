# ConsultYourHealth

Application web de gestion et de suivi médical développée dans le cadre de mon stage chez ID3I.

## Présentation

ConsultYourHealth facilite la gestion des dossiers patients et le suivi des informations médicales par les professionnels de santé.

## Fonctionnalités

- Authentification des utilisateurs
- Gestion des accès selon les rôles
- Consultation et gestion des dossiers patients
- Ajout et modification des informations des patients
- Gestion des antécédents médicaux
- Gestion des notes et prescriptions
- Gestion des rendez-vous

## Technologies

- **Frontend :** Vue.js, TypeScript, Pinia, Axios
- **Backend :** C#, ASP.NET Core Minimal API
- **Base de données :** PostgreSQL, Npgsql
- **Tests :** Playwright

## Installation

### Prérequis

- Node.js et npm
- SDK .NET 10
- PostgreSQL

### Frontend

Depuis la racine du projet :

```bash
cd frontend
npm install
npm run dev
```

### Backend

Configurer les variables d'environnement nécessaires dans `frontend/.env` :

- `DATABASE_URL` : chaîne de connexion PostgreSQL
- `SECRET_KEY` : clé utilisée pour signer les jetons JWT
- `VITE_BASE_URL` : adresse de l'API utilisée par le frontend

Une instance PostgreSQL locale avec le schéma attendu par l'application est nécessaire.

Depuis la racine du projet :

```bash
dotnet restore
dotnet build ConsultYourHealth.sln
dotnet run --project backend/ConsultYourHealth.csproj
```

## Tests automatisés

Les tests end-to-end sont réalisés avec Playwright.

Pour installer le navigateur Chromium :

```bash
npx playwright install chromium
```

Pour afficher les tests détectés :

```bash
npx playwright test --list
```

Pour exécuter les tests :

```bash
npx playwright test
```

Les tests nécessitant une authentification utilisent les variables d'environnement `TEST_USER`, `TEST_PASSWORD` et `TEST_PATIENT_ID`. Ils nécessitent une base de test configurée.

## Contexte

Projet réalisé dans le cadre d'une expérience professionnelle en développement logiciel.

Participation au développement frontend et backend, à la gestion des données patients et à la mise en place de tests fonctionnels.

Aucune donnée médicale réelle ni information confidentielle n'est destinée à être publiée dans ce dépôt.