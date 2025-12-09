<template>
  <p class="status-text">Waiting for players<span class="dots">{{ dots }}</span></p>
  <div class="players-container">
    <div
        v-for="player in game.players"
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
  <div class="button-group">
    <button class="btn-secondary" @click="handleCancel">Cancel</button>
    <button class="btn-primary" @click="handleStartGame">Start Game</button>
  </div>
</template>

<script setup lang="ts">
import {useGameStore} from "../../stores/gameStore.ts";
import {useAuthStore} from "../../stores/authStore.ts";
import {useRouter} from "vue-router";
import {computed, ref, onMounted, onUnmounted} from "vue";

const router = useRouter()
const authStore = useAuthStore()
const gameStore = useGameStore()
const dotCount = ref(0)
let dotInterval: NodeJS.Timeout | null = null

const game = computed(() => gameStore.gameRoom!)

const dots = computed(() => '.'.repeat(dotCount.value))

onMounted(() => {
  dotInterval = setInterval(() => {
    dotCount.value = dotCount.value === 3 ? 0 : dotCount.value + 1
  }, 500)
})

onUnmounted(() => {
  if (dotInterval) {
    clearInterval(dotInterval)
  }
})

function handleStartGame(): void {
  // TODO: Implement start game logic
  console.log('Start game')
}

async function handleCancel(): Promise<void> {
  await gameStore.leaveRoom()
  await router.push('/rooms')
}

function handleLogout(): void {
  authStore.logout()
}

</script>

<style scoped>
.status-text {
  font-size: 1.2rem;
  margin-bottom: 24px;
  font-weight: 500;
  color: var(--dota-subtitle-color);
  text-align: center;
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

.btn-primary {
  background: linear-gradient(135deg, var(--dota-discord-gradient-start) 0%, var(--dota-discord-gradient-end) 100%);
  color: white;
  border: 2px solid var(--dota-discord-border);
  padding: 12px 24px;
  border-radius: 8px;
  cursor: pointer;
  font-size: 1em;
  font-weight: 600;
  width: 100%;
  transition: all 0.3s ease;
  box-shadow: 0 4px 15px var(--dota-discord-shadow), inset 0 1px 0 rgba(255, 255, 255, 0.08);
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.4);
  margin-top: 16px;
}

.btn-primary:hover {
  background: linear-gradient(135deg, var(--dota-discord-hover-start) 0%, var(--dota-discord-hover-end) 100%);
  border-color: var(--dota-discord-hover-border);
  transform: translateY(-2px);
  box-shadow: 0 6px 20px var(--dota-discord-hover-shadow), inset 0 1px 0 rgba(255, 255, 255, 0.12);
}

.btn-primary:active {
  transform: translateY(0);
  box-shadow: 0 2px 10px var(--dota-discord-shadow), inset 0 1px 0 rgba(255, 255, 255, 0.08);
}

.button-group {
  display: flex;
  gap: 12px;
  margin-top: 16px;
}

.btn-secondary {
  background: linear-gradient(135deg, #555555 0%, #3a3a3a 100%);
  color: #d0d0d0;
  border: 2px solid #666666;
  padding: 12px 24px;
  border-radius: 8px;
  cursor: pointer;
  font-size: 1em;
  font-weight: 600;
  flex: 1;
  transition: all 0.3s ease;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.2), inset 0 1px 0 rgba(255, 255, 255, 0.04);
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.4);
}

.btn-secondary:hover {
  background: linear-gradient(135deg, #666666 0%, #4a4a4a 100%);
  border-color: #777777;
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.3), inset 0 1px 0 rgba(255, 255, 255, 0.06);
}

.btn-secondary:active {
  transform: translateY(0);
  box-shadow: 0 2px 6px rgba(0, 0, 0, 0.2), inset 0 1px 0 rgba(255, 255, 255, 0.04);
}

.button-group .btn-primary {
  flex: 1;
  margin-top: 0;
}
</style>