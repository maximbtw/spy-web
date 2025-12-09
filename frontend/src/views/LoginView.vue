<template>
  <div class="login-container">

    <div class="login-card">
      <h1>Spy Game</h1>
      <p class="subtitle">A social deduction game</p>
      
      <div v-if="authStore.loading" class="loading">
        <p>Checking authentication...</p>
      </div>
      
      <div v-else>
        <button @click="handleLogin" class="discord-button">
          <svg width="20" height="20" viewBox="0 0 71 55" fill="currentColor">
            <path d="M60.7125 7.89583C55.9708 5.22917 50.9958 3.0625 45.8333 1.45833C45.1875 2.60417 44.6458 4.02083 44.2708 5.4375C38.7708 4.27083 33.1458 4.27083 27.5208 5.4375C27.1458 4.02083 26.6042 2.60417 25.9583 1.45833C20.7708 3.0625 15.7708 5.22917 11.0208 7.89583C4.64583 20.1458 2.1875 32.1458 3.39583 44.0208C8.52083 46.7708 13.6458 48.7708 18.8958 50.1458C19.6458 48.7708 20.3125 47.3542 20.8542 45.8958C16.1458 44.7708 11.6458 43.1458 7.39583 41.1042C7.9375 41.5208 8.47917 41.9375 9.02083 42.3542C13.1458 44.1458 17.4375 45.5208 21.8125 46.5208C22.6458 47.1042 23.5208 47.6458 24.4375 48.1458C30.5208 50.1458 36.8125 50.7708 43.0625 50.0208C44.1458 48.5208 45.1458 46.9375 46.0208 45.2708C51.3958 44.2708 56.6458 42.8958 61.7708 41.1042C61.8958 40.9792 62.0208 40.8542 62.1458 40.7292C63.5208 28.5208 60.5208 16.8958 60.7125 7.89583ZM24.1458 38.1458C20.1458 38.1458 16.7708 35.1458 16.7708 31.3958C16.7708 27.6458 20.0208 24.6458 24.1458 24.6458C28.2708 24.6458 31.6458 27.6458 31.5208 31.3958C31.5208 35.1458 28.1458 38.1458 24.1458 38.1458ZM46.8542 38.1458C42.8542 38.1458 39.4792 35.1458 39.4792 31.3958C39.4792 27.6458 42.7292 24.6458 46.8542 24.6458C50.9792 24.6458 54.3542 27.6458 54.2292 31.3958C54.2292 35.1458 50.8542 38.1458 46.8542 38.1458Z"/>
          </svg>
          Login with Discord
        </button>
        
        <p class="info-text">
          You need to log in with Discord to play Spy Game
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/authStore.ts'

const router = useRouter()
const authStore = useAuthStore()

onMounted(async () => {
  const isAuthenticated = await authStore.checkAuth()
  if (isAuthenticated) {
    await router.push('/rooms')
  }
})

function handleLogin(): void {
  authStore.login()
}
</script>

<style scoped>
.login-container {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 20px;
}

.login-card {
  background: white;
  border-radius: 16px;
  padding: 48px;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3);
  text-align: center;
  max-width: 400px;
  width: 100%;
}

h1 {
  font-size: 2.5em;
  margin: 0 0 8px 0;
  color: #333;
}

.subtitle {
  color: #666;
  margin-bottom: 32px;
  font-size: 1.1em;
}

.discord-button {
  background: #5865F2;
  color: white;
  border: none;
  padding: 16px 32px;
  font-size: 1.1em;
  font-weight: 600;
  border-radius: 8px;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 12px;
  width: 100%;
  transition: background 0.2s, transform 0.1s;
}

.discord-button:hover {
  background: #4752C4;
  transform: translateY(-2px);
}

.discord-button:active {
  transform: translateY(0);
}

.info-text {
  margin-top: 24px;
  color: #888;
  font-size: 0.9em;
}

.loading {
  padding: 20px;
  color: #666;
}
</style>
