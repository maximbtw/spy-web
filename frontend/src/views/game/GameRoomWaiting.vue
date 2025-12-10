<template>
  <div class="room-code-display">
    {{ gameViewModel.game?.shortCode }}
    <button @click="copyRoomCode" class="copy-btn" title="Copy room code">
      <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
        <path d="M16 4h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2"></path>
        <rect x="8" y="2" width="8" height="4" rx="1" ry="1"></rect>
      </svg>
    </button>
  </div>

  <p class="status-text">Waiting for players
    <span class="dots">{{ dots }}</span>
  </p>

  <div class="players-container">
    <div
        v-for="player in gameViewModel.players"
        :key="player.userId"
        :class="['player-card', { inactive: !player.isActive }]"
    >
      <div class="card-content">
        <img :src="player.avatarUrl" alt="Avatar" class="avatar" />
        <div class="player-info">
          <span class="username">{{ player.username }}</span>
          <span class="state">
            {{ player.isActive ? '' : 'Disconnected' }}
          </span>
        </div>
      </div>
      <svg v-if="player.isHost" class="host-badge" width="20" height="20" viewBox="0 0 24 24" fill="currentColor">
        <path d="M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z"/>
      </svg>
    </div>
  </div>

  <div v-if="gameStore.error" class="error">
    {{ gameStore.error }}
  </div>

  <div class="button-group">
    <button class="btn-secondary" @click="handleCancel">Cancel</button>
    <button class="btn-primary" @click="handleStartGame" :disabled="!gameViewModel.me!.isHost">Start Game</button>
  </div>
</template>

<script setup lang="ts">
import {useGameStore} from "../../stores/gameStore.ts";
import {useRouter} from "vue-router";
import {computed, ref, onMounted, onUnmounted} from "vue";
import {useGameViewModel} from "../../viewModels/gameViewModel.ts";

const router = useRouter()

const gameStore = useGameStore()
const gameViewModel = useGameViewModel();

const dotCount = ref(0)
let dotInterval: number

const dots = computed(() => '.'.repeat(dotCount.value))

onMounted(() => {
  dotInterval = window.setInterval(() => {
    dotCount.value = dotCount.value === 3 ? 0 : dotCount.value + 1
  }, 1000)
})

onUnmounted(() => clearInterval(dotInterval))

async function handleStartGame(): Promise<void> {
  await gameStore.startGame()
}

async function handleCancel(): Promise<void> {
  await gameStore.leaveRoom()
  await router.push('/rooms')
}

function copyRoomCode(): void {
  const roomCode = gameViewModel.game?.shortCode
  if (roomCode) {
    navigator.clipboard.writeText(roomCode)
  }
}

</script>

<style scoped>

.error{
  color: red;
}

.status-text {
  font-size: 1.2rem;
  margin-bottom: 24px;
  font-weight: 500;
  color: var(--dota-subtitle-color);
  text-align: center;
  user-select: none;
}

.dots {
  display: inline-block;
  text-align: left;
}

.players-container {
  display: flex;
  flex-direction: row;
  gap: 12px;
  align-items: flex-start;
  justify-content: center;
  flex-wrap: wrap;
  margin-bottom: 16px;
}

.player-card {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 12px;
  width: 100px;
  transition: all 0.15s ease;
  position: relative;
  user-select: none;
}

.player-card:hover {
  transform: translateY(-2px);
}

.player-card.inactive {
  filter: grayscale(100%);
  opacity: 0.5;
  border-color: #555555;
}

.card-content {
  display: flex;
  flex-direction: column;
  align-items: center;
  width: 100%;
}

.avatar {
  width: 60px;
  height: 60px;
  border-radius: 50%;
  margin-bottom: 8px;
  object-fit: cover;
  border: 2px solid var(--dota-scroll-border);
}

.player-info {
  display: flex;
  flex-direction: column;
  align-items: center;
  width: 100%;
}

.username {
  font-weight: 600;
  color: var(--dota-subtitle-color);
  font-size: 0.85em;
  text-align: center;
  word-break: break-word;
}

.state {
  font-size: 0.7rem;
  color: var(--dota-info-text-color);
  text-align: center;
}

.host-badge {
  position: absolute;
  top: 0;
  left: 50%;
  transform: translateX(-50%);
  width: 24px;
  height: 24px;
  color: #ffd700;
  opacity: 1;
}

.button-group {
  display: flex;
  gap: 12px;
  margin-top: 16px;
}

.btn-secondary {
  flex: 1;
}

.button-group .btn-primary {
  flex: 1;
  margin-top: 0;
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
</style>