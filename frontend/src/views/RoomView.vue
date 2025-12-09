<template>
  <div class="room-container">
    <header class="header">
      <div class="user-info">
        <img :src="authStore.user!.avatarUrl" :alt="authStore.user!.username" class="avatar" />
        <span>{{ authStore.user?.username }}</span>
      </div>

      <div class="header-content">
        <div class="room-info">
          <span class="room-code">Room: {{ game?.shortCode }}</span>
        </div>
        <button @click="handleLeave" class="back-btn">Back</button>
      </div>
    </header>

    <main class="main-content">
      <div v-if="gameStore.loading" class="loading">
        <p>Loading...</p>
      </div>

      <div v-else-if="!game" class="error">
        <p>Room not found</p>
        <button @click="$router.push('/rooms')" class="btn-primary">Go to Rooms</button>
      </div>

      <div v-else-if="game.state == GameState.WaitingForPlayers">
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

    </main>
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

</script>

<style scoped>
.room-container {
  min-height: 100vh;
  background: linear-gradient(135deg, var(--background-color) 0%, var(--primary-color) 100%);
  padding: 20px;
}

.header {
  display: flex;
  justify-content: space-between;
  margin: 0 auto 24px;
  background: white;
  padding: 16px 24px;
  border-radius: 12px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.user-info {
  display: flex;
  align-items: center;
  gap: 12px;
  justify-content: space-between;
}

.avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
}

.header-content {
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 16px;
}

.back-btn {
  background: #6b7280;
  color: white;
  border: none;
  padding: 8px 16px;
  border-radius: 6px;
  cursor: pointer;
  font-size: 0.9em;
}

.back-btn:hover {
  background: #4b5563;
}

.room-info {
  display: flex;
  align-items: center;
  gap: 16px;
  flex-wrap: wrap;
}

.room-code {
  font-weight: 600;
  font-size: 1.1em;
  color: var(--link-color);
}

.main-content {
  margin: 0 auto;
  background: white;
  padding: 32px;
  border-radius: 12px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.loading, .error {
  text-align: center;
  padding: 48px;
  color: #666;
}

</style>

