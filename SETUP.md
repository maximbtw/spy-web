# Quick Setup Guide

## 1. Discord OAuth Configuration

1. Visit https://discord.com/developers/applications
2. Create a new application
3. Go to **OAuth2** → **General**
4. In **Redirects** section, add the following redirect URI:
   - `http://localhost:5144/api/auth/callback`
   - (If using HTTPS, also add: `https://localhost:7039/api/auth/callback`)
5. **Important**: Make sure the redirect URI matches EXACTLY (including http/https and port)
6. Copy **Client ID** and **Client Secret**

## 2. Backend Configuration

Edit `backend/Spy.WepApi/appsettings.Development.json`:

```json
{
  "Discord": {
    "ClientId": "YOUR_CLIENT_ID_HERE",
    "ClientSecret": "YOUR_CLIENT_SECRET_HERE"
  }
}
```

## 3. Run the Application

### Option 1: Automatic Startup (Recommended)

Run both backend and frontend together:

```bash
# From project root
npm install  # Install concurrently if not already installed
cd frontend && npm install && cd ..  # Install frontend dependencies
npm run dev  # Start both servers
```

This will automatically start:
- Backend on `http://localhost:5144`
- Frontend on `http://localhost:5173`

### Option 2: Manual Startup

**Terminal 1 - Backend:**
```bash
cd backend/Spy.WepApi
dotnet restore
dotnet run
```

Backend will start on: `http://localhost:5144`

**Note:** Backend and frontend run independently. For the best development experience, use Option 1 to run both servers simultaneously.

**Terminal 2 - Frontend (if not auto-started):**
```bash
cd frontend
npm install
npm run dev
```

Frontend will start on: `http://localhost:5173`

## 4. Access the Application

Open your browser and navigate to: `http://localhost:5173`