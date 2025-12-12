<template>
  <div class="container">
    <div class="modal">
      <Dota2HeroesScrollBox/>
      <h1>SPY <img :src="spyLogo" alt="spy logo" class="spy-logo"> GAME</h1>
      <p class="subtitle">A social deduction game</p>

      <button @click="handleLogin" class="discord-button">
        <img class="discord-img" :src="discord" alt="discord"/>
        Login with Discord
      </button>

      <button @click="handleLogin" class="telegram-button" disabled>
        <img class="telegram-img" :src="telegram" alt="telegram"/>
        Login with Telegram
      </button>

      <p class="info-text">
        You need to log in to play Spy.
      </p>
    </div>
  </div>
</template>

<script setup lang="ts">
import {onMounted} from 'vue'
import {useRouter} from 'vue-router'
import {useAuthStore} from '../stores/authStore.ts'

import spyLogo from '../assets/spy-logo.png'
import telegram from '../assets/telegram-logo.png';
import discord from '../assets/discord-logo.png';
import Dota2HeroesScrollBox from "../components/Dota2HeroesScrollBox.vue";

const router = useRouter()
const authStore = useAuthStore()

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
.container {
  display: flex;
  align-items: center;
  justify-content: center;
}

.modal {
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  text-align: center;
  max-width: 400px;
  width: 100%;
}

h1 {
  font-size: 2.9em;
  margin: 0 0 4px 0;
  color: var(--title-color);
  text-shadow: 0 0 15px var(--title-shadow), 0 2px 4px rgba(0, 0, 0, 0.6);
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
  filter: brightness(60%) saturate(100%) invert(100%) sepia(50%) saturate(100%) hue-rotate(330deg);
  user-select: none;
  -webkit-user-select: none;
  -moz-user-select: none;
  -ms-user-select: none;
  pointer-events: none;
}

.subtitle {
  color: var(--subtitle-color);
  margin: 0 0 128px 0;
  font-size: 1.1em;
}

.discord-button {
  background: linear-gradient(135deg, #5865F2 0%, #4752C4 100%);
  color: #ffffff;
  border: 2px solid #7289DA;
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
  box-shadow: 0 4px 15px rgba(88, 101, 242, 0.2), inset 0 1px 0 rgba(255, 255, 255, 0.08);
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.4);
}

.discord-button:hover {
  background: linear-gradient(135deg, #6D77F3 0%, #5561D9 100%);
  border-color: #8BA3E8;
  transform: translateY(-2px);
  box-shadow: 0 6px 20px rgba(88, 101, 242, 0.3), inset 0 1px 0 rgba(255, 255, 255, 0.12);
}

.discord-button:active {
  transform: translateY(0);
  box-shadow: 0 2px 10px rgba(88, 101, 242, 0.2), inset 0 1px 0 rgba(255, 255, 255, 0.08);
}

.telegram-button {
  background: linear-gradient(135deg, #0088cc 0%, #0066aa 100%);
  color: #e8e8e8;
  border: 2px solid #0099dd;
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
  box-shadow: 0 4px 15px rgba(0, 136, 204, 0.2), inset 0 1px 0 rgba(255, 255, 255, 0.08);
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.4);
  margin-top: 12px;
}

.telegram-button:hover {
  background: linear-gradient(135deg, var(#0099dd) 0%, var(#0077bb) 100%);
  border-color: #00aaee;
  transform: translateY(-2px);
  box-shadow: 0 6px 20px rgba(0, 136, 204, 0.3), inset 0 1px 0 rgba(255, 255, 255, 0.12);
}

.telegram-button:active {
  transform: translateY(0);
  box-shadow: 0 2px 10px rgba(0, 136, 204, 0.2), inset 0 1px 0 rgba(255, 255, 255, 0.08);
}

.telegram-button:disabled {
  background: linear-gradient(135deg, #555555 0%, #3a3a3a 100%);
  border-color: #666666;
  color: #888888;
  cursor: not-allowed;
  opacity: 0.5;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.3), inset 0 1px 0 rgba(255, 255, 255, 0.04);
}

.discord-img {
  width: 20px;
  height: 20px;
}

.telegram-img {
  width: 20px;
  height: 20px;
}

.info-text {
  margin: 6px 0 0 0;
  color: var(--info-text-color);
  font-size: 0.9em;
}
</style>