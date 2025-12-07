# 🚀 Быстрый старт

## Автоматический запуск (рекомендуется)

Запускает одновременно backend и frontend одной командой:

```bash
# 1. Установите зависимости в корне проекта
npm install

# 2. Установите зависимости frontend
cd frontend
npm install
cd ..

# 3. Запустите оба сервера
npm run dev
```

Это автоматически запустит:
- **Backend** на `http://localhost:5144`
- **Frontend** на `http://localhost:5173`

## Альтернативный способ

### Вариант 1: Через .NET SPA Proxy

Backend автоматически запустит frontend при старте (на основе настроек в `.csproj`):

```bash
cd backend/Spy.WepApi
dotnet run
```

Backend запустится на `http://localhost:5144` и автоматически запустит frontend на `http://localhost:5173`.

### Вариант 2: Ручной запуск

**Терминал 1 - Backend:**
```bash
cd backend/Spy.WepApi
dotnet run
```

**Терминал 2 - Frontend:**
```bash
cd frontend
npm run dev
```

## Доступ к приложению

После запуска откройте браузер и перейдите на:
- `http://localhost:5173` (frontend)
- или `http://localhost:5144` (backend с проксированием frontend)

## Примечания

- При использовании `npm run dev` из корня проекта оба сервера запускаются параллельно
- Backend автоматически перезагружается при изменении кода (через `dotnet watch`)
- Frontend автоматически перезагружается при изменении кода (через Vite HMR)


