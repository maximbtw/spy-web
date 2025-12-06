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

The SPA proxy will automatically route API calls to the backend.

## Troubleshooting

### Discord OAuth not working?
- Verify redirect URI matches exactly: `http://localhost:5144/api/auth/callback`
- Check that Client ID and Secret are correct in `appsettings.Development.json`
- Ensure the Discord application is not in "Maintenance Mode"

### CORS errors?
- Backend CORS is configured for `http://localhost:5173` and `https://localhost:5173`
- Make sure you're accessing the frontend on the correct port

### API calls failing?
- Verify backend is running on port 5144
- Check Vite proxy configuration in `frontend/vite.config.js`
- Ensure both servers are running

### Room not updating?
- Room state refreshes every 2 seconds via polling
- Check browser console for errors
- Verify you're authenticated (check Network tab for `/api/auth/me`)

## Development Notes

- All data is **in-memory** - restarting the backend clears all rooms and sessions
- Minimum 3 players required to start a game
- Room codes are 6 characters, case-insensitive
- Sessions persist until logout or server restart

