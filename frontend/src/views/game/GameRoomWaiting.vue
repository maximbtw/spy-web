<template>
  <main class="main-content">
    <div class="from">
      <div class="room-code-display">
        {{ gameViewModel.game?.shortCode }}
        <button @click="copyRoomCode" class="copy-btn">
          <img class="copy-img" :src="copy" alt="Copy Img"/>
        </button>
      </div>

      <p class="status-text">Waiting for players
        <span class="dots">{{ dots }}</span>
      </p>

      <div class="players-container">
        <PlayerCard
            v-for="player in gameViewModel.players"
            :key="player.userId"
            :player="player"/>
      </div>

      <div v-if="gameStore.error" class="error">
        {{ gameStore.error }}
      </div>

      <div class="button-group">
        <button class="btn-secondary" @click="handleCancel">Cancel</button>
        <button class="btn-primary" @click="handleStartGame" :disabled="!gameViewModel.me!.isHost">Start Game</button>
      </div>
    </div>
  </main>
</template>

<script setup lang="ts">
import {useGameStore} from "../../stores/gameStore.ts";
import {useRouter} from "vue-router";
import {computed, ref, onMounted, onUnmounted} from "vue";
import {useGameViewModel} from "../../viewModels/gameViewModel.ts";
import PlayerCard from "../../components/PlayerCard.vue";
import copy from "../../assets/copy.png";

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
.main-content {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 100vh;
}

.from{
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

.error {
  color: var(--validation-error-color);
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

.copy-img {
  top: 0;
  left: 50%;
  transform: translateX(-50%);
  width: 24px;
  height: 24px;
  opacity: 1;
  filter: hue-rotate(0deg) saturate(500%) brightness(0.8);
}

</style>