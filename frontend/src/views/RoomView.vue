<template>
  <div class="room-container">
    <main class="main-content">
      <div v-if="gameStore.loading" class="loading">
        <p>Loading...</p>
      </div>

      <div v-else-if="!game" class="error">
        <p>Room not found</p>
        <button @click="$router.push('/rooms')" class="btn-primary">Go to Rooms</button>
      </div>

      <div v-else>
        <div class="room-code-display">
          {{ game?.shortCode }}
          <button @click="copyRoomCode" class="copy-btn" title="Copy room code">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M16 4h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2"></path>
              <rect x="8" y="2" width="8" height="4" rx="1" ry="1"></rect>
            </svg>
          </button>
        </div>

        <div v-if="game.state == GameState.WaitingForPlayers">
          <GameRoomWaiting></GameRoomWaiting>
        </div>
        <div v-else-if="game.state == GameState.InProgress">
          <GameRoomPlay></GameRoomPlay>
        </div>
        <div v-else-if="game.state == GameState.RoundFinished">
          <GameRoomFinishRound></GameRoomFinishRound>
        </div>
        <div v-else-if="game.state == GameState.Finished">
          <GameRoomFinish></GameRoomFinish>
        </div>
      </div>

    </main>

    <header class="header">
      <div class="user-info">
        <img :src="authStore.user!.avatarUrl" :alt="authStore.user!.username" class="avatar" />
        <span>{{ authStore.user?.username }}</span>
      </div>

      <button @click="handleLeave" class="logout-btn" title="Leave">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
          <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"></path>
          <polyline points="16 17 21 12 16 7"></polyline>
          <line x1="21" y1="12" x2="9" y2="12"></line>
        </svg>
      </button>
    </header>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, onUnmounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../stores/authStore.ts'
import { useGameStore } from '../stores/gameStore.ts'
import {GameState} from "../types/game/gameState.ts";
import GameRoomWaiting from "./game/GameRoomWaiting.vue";
import GameRoomFinishRound from "./game/GameRoomFinishRound.vue";
import GameRoomPlay from "./game/GameRoomPlay.vue";
import GameRoomFinish from "./game/GameRoomFinish.vue";
import '../assets/dota2heroes.css'

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()
const gameStore = useGameStore()

const game = computed(() => gameStore.gameRoom)


onMounted(async () => {
  const roomId = route.params.id as string
  await gameStore.joinRoom(null, roomId)
})

onUnmounted(async () => {
  await gameStore.leaveRoom()
})

async function handleLeave(): Promise<void> {
  await gameStore.leaveRoom()
  await router.push('/rooms')
}

function copyRoomCode(): void {
  const roomCode = game.value?.shortCode
  if (roomCode) {
    navigator.clipboard.writeText(roomCode)
  }
}

</script>

<style scoped>
.room-container {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, var(--dota-bg-gradient-start) 0%, #1f1f1f 25%, var(--dota-bg-gradient-mid) 50%, #262626 75%, var(--dota-bg-gradient-end) 100%);
  padding: 20px;
  position: relative;
}

.header {
  display: flex;
  justify-content: center;
  align-items: center;
  position: relative;
  z-index: 100;
  gap: 12px;
  max-width: 600px;
  width: 100%;
  margin-top: 16px;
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
  border: 1px solid var(--dota-scroll-border);
  display: none;
}

.room-code-display {
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 2.5em;
  font-weight: 700;
  color: var(--dota-title-color);
  text-shadow: 0 0 15px var(--dota-title-shadow), 0 2px 4px rgba(0, 0, 0, 0.6);
  letter-spacing: 4px;
  margin-bottom: 32px;
  padding: 16px;
  background: rgba(0, 0, 0, 0.2);
  border: 2px solid var(--dota-scroll-border);
  border-radius: 8px;
  font-family: 'Courier New', monospace;
  position: relative;
}

.copy-btn {
  position: absolute;
  right: 16px;
  background: none;
  color: var(--dota-subtitle-color);
  border: none;
  padding: 4px;
  cursor: pointer;
  transition: all 0.3s ease;
  display: flex;
  align-items: center;
  justify-content: center;
  margin: 0;
}

.copy-btn:hover {
  color: var(--dota-title-color);
  transform: scale(1.1);
}

.copy-btn:active {
  transform: scale(0.95);
}

.logout-btn {
  background: none;
  color: var(--dota-subtitle-color);
  border: none;
  padding: 4px;
  border-radius: 4px;
  cursor: pointer;
  transition: all 0.3s ease;
  display: flex;
  align-items: center;
  justify-content: center;
}

.logout-btn:hover {
  color: #d32f2f;
  background: rgba(211, 47, 47, 0.1);
}

.logout-btn:active {
  opacity: 0.8;
}

.main-content {
  max-width: 600px;
  width: 100%;
  background: linear-gradient(145deg, var(--dota-card-gradient-start) 0%, var(--dota-card-gradient-end) 100%);
  border: 2px solid var(--dota-card-border);
  padding: 24px 48px 48px 48px;
  border-radius: 12px;
  box-shadow: 0 20px 60px var(--dota-card-shadow), 0 0 40px var(--dota-card-shadow-inner);
  position: relative;
  z-index: 1;
}

.loading, .error {
  text-align: center;
  padding: 48px;
  color: var(--dota-subtitle-color);
}

.error .btn-primary {
  background: linear-gradient(135deg, var(--dota-discord-gradient-start) 0%, var(--dota-discord-gradient-end) 100%);
  color: white;
  border: 2px solid var(--dota-discord-border);
  padding: 12px 24px;
  border-radius: 8px;
  cursor: pointer;
  font-size: 1em;
  font-weight: 600;
  transition: all 0.3s ease;
  box-shadow: 0 4px 15px var(--dota-discord-shadow), inset 0 1px 0 rgba(255, 255, 255, 0.08);
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.4);
  display: inline-block;
  margin-top: 16px;
}

.error .btn-primary:hover {
  background: linear-gradient(135deg, var(--dota-discord-hover-start) 0%, var(--dota-discord-hover-end) 100%);
  border-color: var(--dota-discord-hover-border);
  transform: translateY(-2px);
  box-shadow: 0 6px 20px var(--dota-discord-hover-shadow), inset 0 1px 0 rgba(255, 255, 255, 0.12);
}

</style>

