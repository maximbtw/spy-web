<template>
  <header class="page-header">
    <div class="header-title"> Spy Game</div>

    <div v-if="authStore.user" class="user-info">
      <img :src="authStore.user.avatarUrl" :alt="authStore.user.username" class="avatar"/>
      <span>{{ authStore.user.username }}</span>
      <button @click="handleLogout" class="logout-btn" title="Logout">
        <img class="logout-img" :src="logout" alt="Logout"/>
      </button>
    </div>
  </header>
</template>

<script setup lang="ts">
import {useAuthStore} from "../stores/authStore.ts";
import logout from "../assets/logout.png";

const authStore = useAuthStore()

function handleLogout(): void {
  authStore.logout()
}
</script>

<style scoped>
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  position: sticky;
  top: 0;
  z-index: 100;
  gap: 12px;
  padding: 12px 24px;
  transition: background 0.4s ease, box-shadow 0.3s ease;
  box-shadow: 0 2px 10px rgba(0,0,0,0.5);
}

.header-title {
  color: var(--dota-title-color);
}

.user-info {
  display: flex;
  align-items: center;
  gap: 8px;
  color: var(--dota-subtitle-color);
  font-size: 0.9em;
}

.avatar {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  object-fit: cover;
}

.logout-btn {
  background: none;
  border: none;
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  padding: 0 10px;
}

.logout-img {
  width: 20px;
  height: 20px;
  transition: filter 0.5s ease;
}

.logout-btn:hover .logout-img {
  filter: brightness(0) saturate(100%) invert(33%) sepia(93%) saturate(700%) hue-rotate(345deg) brightness(1) contrast(1);
}
</style>