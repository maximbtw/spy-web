# 🛠 Setup Guide

This guide explains how to set up and run the **Spy Web** application.

---

## Prerequisites

Before you begin, ensure you have the following installed:

| Requirement | Version |
| :--- | :--- |
| **.NET SDK** | 10.0 (stable) |
| **Node.js** | 22.12+ or 24.x (LTS) |
| **Docker** | Desktop or Engine with Compose |
| **Package Manager** | npm (comes with Node.js) |

---

##  1. Authentication Configuration

For authentication to work, choose one of the following options:

### Option A: Discord OAuth (Production / Full Local)
Required for testing the real login flow.

1. Visit the [Discord Developer Portal](https://discord.com/developers/applications).
2. Create a new application.
3. Go to **OAuth2** → **General**.
4. In the **Redirects** section, add: `http://localhost:5144/signin-discord`.
5. Copy your **Client ID** and **Client Secret**.
6. Update `backend/Spy.WebApi/appsettings.json`:
   ```json
   "DiscordOptions": {
     "ClientId": "YOUR_CLIENT_ID",
     "ClientSecret": "YOUR_CLIENT_SECRET"
   }

### Option B: Development Auth (Local Debug only)
If you want to skip Discord setup for local development:
- Set `VITE_AUTH_TYPE=dev` in your `frontend/.env` file.
- **Note:** This will only work locally under debugging.

---

## 2. Running Locally

### Steps
1. **Backend:**
   ```bash
   cd backend/Spy.WepApi
   dotnet restore
   dotnet run
   ```
   The backend will start on `http://localhost:5144`.

2. **Frontend:**
   ```bash
   cd frontend
   npm install
   npm run dev
   ```
   The frontend will be available at `http://localhost:5173`.

---

## 3. Running with Docker

### Prerequisites
- Docker and Docker Compose

### Steps
1. Create a `.env` file in the root directory and provide the necessary environment variables (see `docker-compose.yml` for required variables like `DISCORD_CLIENT_ID`, `DISCORD_CLIENT_SECRET`, `WEB_URL`).
2. Run the following command from the project root:
   ```bash
   docker-compose up --build
   ```
3. The application will be accessible based on your `nginx-proxy` configuration. By default, the frontend is mapped to port `8081` on the host.

---

## 4. Access the Application

- Local development: `http://localhost:5173`
- Docker: `http://localhost:8081` (or via proxy)