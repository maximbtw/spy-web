<template>
  <div class="login-container">
    <div class="matrix-waterfall">
      <div v-for="col in 12" :key="col" class="waterfall-column" :style="{ '--duration': (4 + Math.random() * 3) + 's', '--delay': -(Math.random() * 5) + 's' }">
        <span :class="`d2mh d2mh-${heroes[Math.floor(Math.random() * heroes.length)]}`"></span>
      </div>
    </div>
    <div class="login-card">
      <div class="scroll-container">
        <div class="icon-scroll">
          <div class="icon-scroll-track">
            <span v-for="(hero, index) in heroes" :key="index" :class="`d2mh d2mh-${hero}`"></span>
          </div>
        </div>
      </div>
      <h1>SPY <img :src="spyLogo" alt="spy logo" class="spy-logo"> GAME</h1>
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
          You need to log in with Discord
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/authStore.ts'
import '../assets/dota2heroes.css'
import spyLogo from '../assets/spy-logo.png'

const router = useRouter()
const authStore = useAuthStore()

const heroes = Array.from({ length: 120 }, (_, i) => i)

onMounted(async () => {
  const isAuth = await authStore.checkAuth()
  if (isAuth) {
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
  background: linear-gradient(135deg, #0a0e27 0%, #1a1a2e 50%, #16213e 100%);
  padding: 20px;
}

.login-card {
  background: linear-gradient(145deg, #1a1d2e 0%, #0f1419 100%);
  border: 2px solid #8b3a2a;
  border-radius: 16px;
  padding: 48px;
  box-shadow: 0 20px 60px rgba(139, 58, 42, 0.2), 0 0 40px rgba(139, 58, 42, 0.08);
  text-align: center;
  max-width: 400px;
  width: 100%;
}

h1 {
  font-size: 2.9em;
  margin: 0 0 4px 0;
  color: #d9573b;
  text-shadow: 0 0 15px rgba(217, 87, 59, 0.3), 0 2px 4px rgba(0, 0, 0, 0.6);
  font-weight: 700;
  letter-spacing: 2px;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 4px;
}

.spy-logo {
  height: 1em;
  width: auto;
  display: inline-block;
  filter: brightness(10%) saturate(100%) invert(60%) sepia(40%) saturate(400%) hue-rotate(330deg);
  user-select: none;
  -webkit-user-select: none;
  -moz-user-select: none;
  -ms-user-select: none;
  pointer-events: none;
}

.subtitle {
  color: #a8b2c1;
  margin: 0 0 54px 0;
  font-size: 1.1em;
}

.discord-button {
  background: linear-gradient(135deg, #9b3a28 0%, #6b2818 100%);
  color: #e8e8e8;
  border: 2px solid #b84a35;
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
  transition: all 0.3s ease;
  box-shadow: 0 4px 15px rgba(155, 58, 40, 0.25), inset 0 1px 0 rgba(255, 255, 255, 0.08);
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.4);
}

.discord-button:hover {
  background: linear-gradient(135deg, #b04430 0%, #7d2f1e 100%);
  border-color: #c95a42;
  transform: translateY(-2px);
  box-shadow: 0 6px 20px rgba(155, 58, 40, 0.35), inset 0 1px 0 rgba(255, 255, 255, 0.12);
}

.discord-button:active {
  transform: translateY(0);
  box-shadow: 0 2px 10px rgba(155, 58, 40, 0.25), inset 0 1px 0 rgba(255, 255, 255, 0.08);
}

.info-text {
  margin: 6px 0 0 0;
  color: #5a6a79;
  font-size: 0.9em;
}

.loading {
  padding: 20px;
  color: #a8b2c1;
}

.scroll-container {
  border: 2px solid #8b7a3a;
  border-radius: 12px;
  padding: 8px;
  margin-bottom: 12px;
  box-shadow: 0 4px 15px rgba(166, 138, 58, 0.08), inset 0 1px 0 rgba(166, 138, 58, 0.1), inset 0 0 20px rgba(166, 138, 58, 0.02);
  overflow: hidden;
  position: relative;
  background: linear-gradient(145deg, #0a0d15 0%, #0f1419 100%);
}

.icon-scroll {
  width: 100%;
  overflow: hidden;
  height: 36px;
  position: relative;
  user-select: none;
  -webkit-user-select: none;
  -moz-user-select: none;
  -ms-user-select: none;
  margin: 0;
  padding: 0;
}

.icon-scroll::before,
.icon-scroll::after {
  content: '';
  position: absolute;
  top: 0;
  width: 60px;
  height: 100%;
  z-index: 1;
  pointer-events: none;
}

.icon-scroll::before {
  left: 0;
  background: linear-gradient(to right, rgba(15, 20, 25, 1), transparent);
}

.icon-scroll::after {
  right: 0;
  background: linear-gradient(to left, rgba(15, 20, 25, 1), transparent);
}

.icon-scroll-track {
  display: flex;
  gap: 8px;
  animation: scroll 40s linear infinite;
  will-change: transform;
  transform: translateZ(0);
  backface-visibility: hidden;
}

.icon-scroll-track .d2mh {
  flex-shrink: 0;
  pointer-events: none;
  user-select: none;
  transform: translateZ(0);
  backface-visibility: hidden;
}

@keyframes scroll {
  0% {
    transform: translateX(0);
  }
  100% {
    transform: translateX(calc(-32px * 139 - 8px * 139));
  }
}

.matrix-waterfall {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  pointer-events: none;
  overflow: hidden;
  z-index: 0;
  display: flex;
  justify-content: space-around;
}

.waterfall-column {
  display: flex;
  flex-direction: column;
  animation: waterfall var(--duration) linear infinite;
  animation-delay: var(--delay, 0s);
}

.waterfall-column .d2mh {
  width: 32px;
  height: 32px;
  opacity: 0.35;
  filter: brightness(0.9);
}

@keyframes waterfall {
  0% {
    transform: translateY(-500px);
    opacity: 0;
  }
  5% {
    opacity: 0.35;
  }
  95% {
    opacity: 0.35;
  }
  100% {
    transform: translateY(100vh);
    opacity: 0;
  }
}
</style>