<template>
  <header class="page-header" @click.self="scrollToTop">
    <AppTittle class="app-tittle" @click="handleToHomeClick"/>

    <div class="user-info">
      <v-menu location="bottom">
        <template #activator="{ props }">
          <v-btn v-bind="props" variant="text" icon title="{{$t('header.language')}}">
            <v-icon size="22">mdi-translate</v-icon>
          </v-btn>
        </template>
        <v-list density="compact">
          <v-list-item @click="changeLang('en')" :active="locale === 'en'">
            <v-list-item-title>{{$t('header.en')}}</v-list-item-title>
          </v-list-item>
          <v-list-item @click="changeLang('ru')" :active="locale === 'ru'">
            <v-list-item-title>{{$t('header.ru')}}</v-list-item-title>
          </v-list-item>
        </v-list>
      </v-menu>

      <template v-if="authStore.user">
      <img :src="authStore.user.avatarUrl" :alt="authStore.user.username" class="avatar"/>
      <span>{{ authStore.user.username }}</span>

      <v-btn
          @click="handleLogout"
          class="logout-btn"
          :title="$t('common.logout')"
          icon
          variant="text"
      >
        <v-icon size="24">mdi-logout</v-icon>
      </v-btn>
      </template>
    </div>
  </header>
</template>

<script setup lang="ts">
import {useAuthStore} from "../stores/authStore.ts";
import AppTittle from "./AppTittle.vue";
import router from "../config/router.ts";
import {useI18n} from 'vue-i18n'
import {setLocale} from '../config/i18n'
import {useGameStore} from "../stores/gameStore.ts";

const authStore = useAuthStore()
const gameStore = useGameStore()

const { locale } = useI18n()

async function handleToHomeClick() {
  await router.push({ name: 'Games' })
}

function handleLogout(): void {
  authStore.logout()
}

function scrollToTop() {
  window.scrollTo({
    top: 0,
    behavior: 'smooth'
  });
}

async function changeLang(l: 'en' | 'ru') {
  if (locale.value !== l) {
    setLocale(l)
    await gameStore.reconnect();
  }
}
</script>

<style scoped>
/* ========================================================================
   ОСНОВНОЙ HEADER (Игровой стиль)
   ======================================================================== */
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  position: sticky;
  top: 0;
  z-index: 1000;
  padding: 6px 24px;
  backdrop-filter: blur(5px);
  box-shadow: 0 4px 15px rgba(0, 0, 0, 0.4);
  border-radius: 0;
  overflow: visible;
  height: var(--header-height);
}

.page-header::after {
  content: none;
}

.app-tittle {
  font-size: 18px;
  font-weight: 700;
  user-select: none;
  cursor: pointer;
  color: rgb(var(--v-theme-primary));
  text-shadow: 0 0 5px rgb(var(--v-theme-primary));
  transition: text-shadow 0.2s;
}

/* ========================================================================
   ИНФОРМАЦИЯ О ПОЛЬЗОВАТЕЛЕ
   ======================================================================== */
.user-info {
  display: flex;
  align-items: center;
  gap: 12px;
  color: var(--title-color);
  font-weight: 600;
  font-size: 1em;
  padding: 4px 8px;
}

.avatar {
  width: 36px;
  height: 36px;
  border-radius: 50%;
  object-fit: cover;
  user-select: none;
}

/* ========================================================================
   КНОПКА ВЫХОДА (ИКОНКА MDI)
   ======================================================================== */
.logout-btn {
  transition: all 0.2s ease;
}

.logout-btn :deep(.v-icon) {
  transition: color 0.2s ease, text-shadow 0.2s ease;
}

.logout-btn:hover :deep(.v-icon) {
  color: rgb(var(--v-theme-primary)) !important;
  text-shadow: 0 0 6px rgb(var(--v-theme-primary));
}
</style>
