# 🕵️ Spy Game - Web Application

A fully functional social deduction game web application built with .NET 9 Web API backend and Vue 3 frontend. All game state is stored in-memory (no database required).

## 📋 Features

- **Discord OAuth2 Authentication** - Secure login using Discord accounts
- **In-Memory Game Rooms** - Create and join game rooms with unique codes
- **Role Assignment** - Automatic spy/hero role distribution
- **Real-time Updates** - Room state updates via polling
- **SPA Proxy** - Seamless development workflow between frontend and backend

## 🏗️ Project Structure

```
spy-web/
├── backend/
│   └── Spy.WepApi/          # .NET 9 Web API
│       ├── Controllers/     # API endpoints
│       ├── Models/          # Data models and DTOs
│       ├── Services/        # Business logic (RoomService, SessionService)
│       └── Program.cs       # Application entry point
├── frontend/                # Vue 3 + Vite + TypeScript application
│   ├── src/
│   │   ├── views/          # Page components
│   │   ├── stores/         # Pinia state management
│   │   ├── services/       # API service layer
│   │   ├── types/          # TypeScript type definitions
│   │   └── router/         # Vue Router configuration
│   ├── vite.config.ts      # Vite configuration with SPA proxy
│   └── tsconfig.json       # TypeScript configuration
└── README.md
```

## 🚀 Getting Started

### Prerequisites

- **.NET 9 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/9.0)
- **Node.js 18+** - [Download](https://nodejs.org/)
- **Discord Application** - Create one at [Discord Developer Portal](https://discord.com/developers/applications)

### Discord OAuth Setup

1. Go to [Discord Developer Portal](https://discord.com/developers/applications)
2. Create a new application
3. Navigate to **OAuth2** → **General** section
4. In **Redirects**, add redirect URI: `http://localhost:5144/api/auth/callback`
   - **Important**: The redirect URI must match EXACTLY (including `http://`, port `5144`, and path `/api/auth/callback`)
   - If you're using HTTPS, also add: `https://localhost:7039/api/auth/callback`
5. Copy your **Client ID** and **Client Secret**
6. Update `backend/Spy.WepApi/appsettings.Development.json`:

```json
{
  "Discord": {
    "ClientId": "YOUR_DISCORD_CLIENT_ID",
    "ClientSecret": "YOUR_DISCORD_CLIENT_SECRET"
  }
}
```

### Quick Start (Recommended)

**Option 1: Automatic startup (both backend and frontend)**

1. Install root dependencies:
```bash
npm install
```

2. Install frontend dependencies:
```bash
cd frontend
npm install
cd ..
```

3. Run both servers simultaneously:
```bash
npm run dev
```

This will start both the backend (port 5144) and frontend (port 5173) automatically.

### Manual Setup

**Backend Setup:**

1. Navigate to the backend directory:
```bash
cd backend/Spy.WepApi
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Run the backend:
```bash
dotnet run
```

The backend will start on `http://localhost:5144`

**Note:** Backend and frontend need to be run separately. Use `npm run dev` from the project root to start both simultaneously.

**Frontend Setup:**

1. Navigate to the frontend directory:
```bash
cd frontend
```

2. Install dependencies:
```bash
npm install
```

3. Run the development server:
```bash
npm run dev
```

The frontend will start on `http://localhost:5173`

## 🔧 SPA Proxy Configuration

The application uses SPA Proxy for seamless development:

- **Frontend (Vite)**: Runs on `http://localhost:5173`
- **Backend (.NET)**: Runs on `http://localhost:5144`
- **Proxy**: Vite proxies `/api/*` requests to the backend
- **Backend SPA**: .NET serves the frontend in production and proxies to Vite dev server in development

### How It Works

1. **Development Mode**:
   - Frontend dev server runs on port 5173
   - Backend runs on port 5144
   - Vite proxy forwards `/api/*` to `http://localhost:5144`
   - Backend SPA middleware proxies to `http://localhost:5173` for non-API routes

2. **Production Mode**:
   - Backend serves static files from `wwwroot`
   - All routes fall back to `index.html` for client-side routing

## 🎮 How to Play

1. **Login**: Click "Login with Discord" and authorize the application
2. **Create Room**: Click "Create Room" to start a new game room
3. **Join Room**: Enter a 6-character room code or use the room link
4. **Start Game**: Once 3+ players join, the host can start the game
5. **View Roles**: Each player sees their role (Spy or Location)
6. **Play**: The spy tries to guess the location, others try to find the spy!

## 📡 API Endpoints

### Authentication

- `GET /api/auth/login` - Initiate Discord OAuth login
- `GET /api/auth/callback` - OAuth callback handler
- `GET /api/auth/me` - Get current user info
- `POST /api/auth/logout` - Logout current user

### Rooms

- `POST /api/rooms/create` - Create a new game room
  ```json
  { "location": "Airport" } // optional
  ```

- `POST /api/rooms/join` - Join a room by code or ID
  ```json
  { "shortCode": "ABC123" } // or { "roomId": "guid" }
  ```

- `GET /api/rooms/{id}` - Get room details
- `POST /api/rooms/{id}/start` - Start the game (host only)
  ```json
  { "location": "Custom Location" } // optional
  ```

- `POST /api/rooms/{id}/leave` - Leave the room

## 🏛️ Architecture

### Backend

- **Controllers**: Handle HTTP requests and responses
- **Services**: Business logic and in-memory data storage
  - `SessionService`: Manages user sessions
  - `RoomService`: Manages game rooms and game state
- **Models**: Data structures and DTOs
- **Authentication**: Cookie-based authentication with Discord OAuth

### Frontend

- **Vue Router**: Client-side routing with TypeScript
- **Pinia Stores**: TypeScript-based state management
  - `auth`: User authentication state
  - `rooms`: Room and game state
- **API Service**: Axios-based HTTP client with TypeScript types and interceptors
- **Type Definitions**: Full TypeScript support for API responses and models
- **Views**: TypeScript-enabled page components (Login, Rooms, Room)

## 🎯 Game Logic

1. **Room Creation**: Host creates a room, gets a unique 6-character code and GUID
2. **Joining**: Players join using code or direct link
3. **Game Start**: Host starts game when 3+ players are present
4. **Role Assignment**: 
   - One random player becomes the **Spy**
   - All others get the **Location** as their role
5. **Gameplay**: Players discuss and try to identify the spy

## 🔒 Security

- **Authentication**: Discord OAuth2 with cookie-based sessions
- **Authorization**: Protected routes require authentication
- **CORS**: Configured for frontend origin
- **Session Management**: In-memory session storage

## 🛠️ Development

### Building for Production

**Frontend**:
```bash
cd frontend
npm run build
```

This creates a `dist/` folder with production-ready files.

**Backend**:
```bash
cd backend/Spy.WepApi
dotnet publish -c Release
```

### Environment Variables

Backend configuration is in `appsettings.json` and `appsettings.Development.json`:
- `Discord:ClientId` - Discord OAuth Client ID
- `Discord:ClientSecret` - Discord OAuth Client Secret

## 📝 Notes

- All data is stored **in-memory** - no database required
- Sessions and rooms are lost on server restart
- Minimum 3 players required to start a game
- Room codes are 6 characters (alphanumeric, uppercase)
- Room links use GUID format: `/room/{guid}`

## 🚧 Optional Enhancements

- **SignalR/WebSockets**: Real-time updates instead of polling
- **Game Timer**: Add time limits for rounds
- **Voting System**: Allow players to vote on who they think is the spy
- **Game History**: Track game results
- **Multiple Locations**: Support for multiple location options
- **Spectator Mode**: Allow non-players to watch games

## 📄 License

This project is provided as-is for educational purposes.

## 🤝 Contributing

Feel free to submit issues and enhancement requests!

---

**Enjoy playing Spy Game! 🕵️**
