<template>
  <div class="container">
    <div class="modal-overlay">
      <main class="modal">
        <Dota2HeroesScrollBox/>
        <div class="app-tittle-container">
          <AppTittle class="app-tittle"/>
          <p class="subtitle">{{$t('app.subtitle')}}</p>
        </div>

        <v-btn @click="handleLogin" block class="discord-button" size="x-large">
          <v-img class="discord-img" :src="discord" alt="discord"/>
          {{$t('login.loginWithDiscord')}}
        </v-btn>

        <v-btn @click="handleLogin" block class="telegram-button" size="x-large" disabled>
          <v-img class="telegram-img" :src="telegram" alt="telegram" />
          {{$t('login.loginWithTelegram')}}
        </v-btn>

        <p class="info-text">
          {{$t('login.needAuth')}}
        </p>
      </main>
    </div>
  </div>
</template>

<script setup lang="ts">
import {onMounted} from 'vue'
import {useRouter} from 'vue-router'
import {useAuthStore} from '../stores/authStore.ts'

import telegram from '../assets/telegram-logo.png';
import discord from '../assets/discord-logo.png';
import Dota2HeroesScrollBox from "../components/Dota2HeroesScrollBox.vue";
import AppTittle from "../components/AppTittle.vue";

const router = useRouter()
const authStore = useAuthStore()

onMounted(async () => {
  const isAuth = await authStore.checkAuth()
  if (isAuth) {
    await router.push({ name: 'Games' })
  }
})

function handleLogin(): void {
  authStore.login()
}
</script>

<style scoped>
.modal {
  text-align: center;
  max-width: 400px;
  width: 100%;
}

.app-tittle-container {
  display: flex;
  flex-direction: column;
  gap: 1px
}

.app-tittle {
  font-size: 48px;
}

.subtitle {
  color: rgb(var(--v-theme-subtittle));
  margin: 0 0 128px 0;
  font-size: 1.1em;
}

.discord-button {
  background: linear-gradient(135deg, #5865F2 0%, #4752C4 100%);
  padding: 16px 32px;
  border-radius: 8px;
  transition: all 0.3s ease;
  margin-bottom: 12px;
}

.discord-button:hover {
  background: linear-gradient(135deg, #6D77F3 0%, #5561D9 100%);
  transform: translateY(-2px);
}

.telegram-button {
  background: linear-gradient(135deg, #0088cc 0%, #0066aa 100%);
  padding: 16px 32px;
  border-radius: 8px;
  cursor: pointer;
  transition: all 0.3s ease;
}

.telegram-button:hover {
  background: linear-gradient(135deg, var(#0099dd) 0%, var(#0077bb) 100%);
  transform: translateY(-2px);
}

.discord-img {
  width: 20px;
  height: 20px;
  margin-right: 12px;
}

.telegram-img {
  width: 20px;
  height: 20px;
  margin-right: 12px;
}

.info-text {
  margin: 6px 0 0 0;
  font-size: 0.9em;
}
</style>