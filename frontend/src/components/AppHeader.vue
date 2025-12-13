<template>
  <header class="page-header" @click.self="scrollToTop">
    <AppTittle class="app-tittle" @click="handleToHomeClick"/>

    <div v-if="authStore.user" class="user-info">
      <img :src="authStore.user.avatarUrl" :alt="authStore.user.username" class="avatar"/>
      <span>{{ authStore.user.username }}</span>

      <v-btn
          @click="handleLogout"
          class="logout-btn"
          title="Logout"
          icon
          variant="text"
      >
        <v-icon size="24">mdi-logout</v-icon>
      </v-btn>

    </div>
  </header>
</template>

<script setup lang="ts">
import {useAuthStore} from "../stores/authStore.ts";
import AppTittle from "./AppTittle.vue";
import router from "../router";

const authStore = useAuthStore()

async function handleToHomeClick() {
  await router.push('/rooms')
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
}

.page-header::after {
  content: none;
}

.app-tittle {
  font-size: 18px;
  font-weight: 700;
  user-select: none;
  cursor: pointer;
  color: var(--primary-color);
  text-shadow: 0 0 5px rgba(255, 74, 74, 0.5);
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
  color: var(--subtitle-color);
  transition: all 0.2s ease;
}

.logout-btn :deep(.v-icon) {
  color: var(--subtitle-color);
  transition: color 0.2s ease, text-shadow 0.2s ease;
}

.logout-btn:hover {
  background: rgba(255, 74, 74, 0.1) !important;
}

.logout-btn:hover :deep(.v-icon) {
  color: var(--primary-color) !important;
  text-shadow: 0 0 6px var(--primary-color);
}
</style>
