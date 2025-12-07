<template>
  <div class="room-container">
    <header class="header">
      <div class="header-content">
        <button @click="handleLeave" class="back-btn">← Back</button>
        <div class="room-info">
          <span class="room-code">Room: {{ room?.shortCode }}</span>
          <span v-if="room?.location" class="location">📍 {{ room.location }}</span>
        </div>
      </div>
    </header>

    <main class="main-content">
      <div v-if="roomsStore.loading && !room" class="loading">
        <p>Loading room...</p>
      </div>

      <div v-else-if="!room" class="error">
        <p>Room not found</p>
        <button @click="$router.push('/rooms')" class="btn-primary">Go to Rooms</button>
      </div>

      <div v-else>
        <!-- Role Display -->
        <div v-if="room.currentRole" class="role-card">
          <div v-if="room.currentRole === 'Spy'" class="spy-role">
            <h2>🕵️ You are the SPY!</h2>
            <p>Your mission: Figure out the location without revealing you're the spy.</p>
          </div>
          <div v-else class="hero-role">
            <h2>🎯 You are {{ room.currentRole }}</h2>
            <p>Your mission: Find the spy among the players.</p>
          </div>
        </div>

        <!-- Game State -->
        <div class="game-state">
          <span class="state-badge" :class="room.state.toLowerCase()">
            {{ room.state === 'Waiting' ? '⏳ Waiting for players' : '🎮 Game in progress' }}
          </span>
        </div>

        <!-- Character Cards (only when game is in progress) -->
        <div v-if="room.state === 'InProgress'" class="characters-section">
          <CharacterCards />
        </div>

        <!-- Players List -->
        <div class="players-section">
          <h3>Players ({{ room.players.length }})</h3>
          <div class="players-grid">
            <div 
              v-for="player in room.players" 
              :key="player.userId"
              class="player-card"
              :class="{ host: player.isHost, current: player.userId === authStore.user?.discordId }"
            >
              <img v-if="player.avatarUrl" :src="player.avatarUrl" :alt="player.username" class="player-avatar" />
              <div class="player-info">
                <span class="player-name">{{ player.username }}</span>
                <span v-if="player.isHost" class="host-badge">Host</span>
              </div>
              <div v-if="player.role && room.state === 'InProgress'" class="player-role">
                {{ player.role === 'Spy' ? '🕵️' : '🎯' }}
              </div>
            </div>
          </div>
        </div>

        <!-- Actions -->
        <div class="actions">
          <div v-if="room.state === 'Waiting'">
            <div v-if="room.isHost" class="host-actions">
              <input 
                v-model="customLocation" 
                placeholder="Custom location (optional)" 
                class="location-input"
              />
              <button 
                @click="handleStartGame" 
                class="btn-primary start-btn"
                :disabled="room.players.length < 3 || roomsStore.loading"
              >
                🎮 Start Game
              </button>
              <p v-if="room.players.length < 3" class="warning">
                Need at least 3 players to start
              </p>
            </div>
            <div v-else class="waiting-message">
              <p>Waiting for host to start the game...</p>
            </div>
          </div>

          <div v-else class="game-info">
            <p class="game-started">Game has started! Check your role above.</p>
          </div>
        </div>

        <!-- Share Room -->
        <div class="share-section">
          <p>Share this room:</p>
          <div class="share-link">
            <input 
              :value="roomLink" 
              readonly 
              class="link-input"
              ref="linkInput"
            />
            <button @click="copyLink" class="btn-secondary">Copy Link</button>
          </div>
          <p class="share-code">Or share the code: <strong>{{ room.shortCode }}</strong></p>
        </div>
      </div>

      <div v-if="roomsStore.error" class="error-message">
        {{ roomsStore.error }}
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../stores/authStore.ts'
import { useRoomsStore } from '../stores/roomStore.ts'
import { useGameStore } from '../stores/gameStore.ts'
import CharacterCards from '../components/CharacterCards.vue'

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()
const roomsStore = useRoomsStore()
const gameStore = useGameStore()

const customLocation = ref('')
const linkInput = ref<HTMLInputElement | null>(null)

const room = computed(() => roomsStore.currentRoom)

const roomLink = computed(() => {
  if (!room.value) return ''
  return `${window.location.origin}/room/${room.value.id}`
})

onMounted(async () => {
  await loadRoom()
  const roomId = route.params.id as string
  await gameStore.connectToRoom(roomId)
  
  // Подписка на обновления через SignalR
  if (gameStore.connection) {
    gameStore.connection.on('RoomUpdated', () => {
      loadRoom()
    })
  }
})

onUnmounted(async () => {
  await gameStore.disconnect()
})

async function loadRoom(): Promise<void> {
  try {
    const roomId = route.params.id as string
    await roomsStore.fetchRoom(roomId)
  } catch (error) {
    console.error('Failed to load room:', error)
  }
}

async function handleStartGame(): Promise<void> {
  try {
    const roomId = route.params.id as string
    await roomsStore.startGame(roomId, customLocation.value || null)
    customLocation.value = ''
  } catch (error) {
    console.error('Failed to start game:', error)
  }
}

async function handleLeave(): Promise<void> {
  try {
    const roomId = route.params.id as string
    await roomsStore.leaveRoom(roomId)
    router.push('/rooms')
  } catch (error) {
    console.error('Failed to leave room:', error)
    router.push('/rooms')
  }
}

function copyLink(): void {
  if (linkInput.value) {
    linkInput.value.select()
    document.execCommand('copy')
    alert('Link copied to clipboard!')
  }
}
</script>

<style scoped>
.room-container {
  min-height: 100vh;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 20px;
}

.header {
  max-width: 1200px;
  margin: 0 auto 24px;
  background: white;
  padding: 16px 24px;
  border-radius: 12px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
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
  color: #333;
}

.location {
  color: #666;
  font-size: 0.9em;
}

.main-content {
  max-width: 1200px;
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

.role-card {
  margin-bottom: 32px;
  padding: 32px;
  border-radius: 12px;
  text-align: center;
}

.spy-role {
  background: linear-gradient(135deg, #f59e0b 0%, #d97706 100%);
  color: white;
}

.hero-role {
  background: linear-gradient(135deg, #10b981 0%, #059669 100%);
  color: white;
}

.role-card h2 {
  margin: 0 0 12px 0;
  font-size: 2em;
}

.role-card p {
  margin: 0;
  font-size: 1.1em;
  opacity: 0.9;
}

.game-state {
  text-align: center;
  margin-bottom: 24px;
}

.state-badge {
  display: inline-block;
  padding: 8px 16px;
  border-radius: 20px;
  font-weight: 600;
  font-size: 0.9em;
}

.state-badge.waiting {
  background: #fef3c7;
  color: #92400e;
}

.state-badge.inprogress {
  background: #dbeafe;
  color: #1e40af;
}

.players-section {
  margin-bottom: 32px;
}

.players-section h3 {
  margin: 0 0 16px 0;
  color: #333;
}

.players-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
  gap: 16px;
}

.player-card {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px;
  border: 2px solid #e5e7eb;
  border-radius: 8px;
  background: #f9fafb;
  transition: all 0.2s;
}

.player-card.host {
  border-color: #f59e0b;
  background: #fffbeb;
}

.player-card.current {
  border-color: #667eea;
  background: #eef2ff;
}

.player-avatar {
  width: 48px;
  height: 48px;
  border-radius: 50%;
}

.player-info {
  flex: 1;
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.player-name {
  font-weight: 600;
  color: #333;
}

.host-badge {
  font-size: 0.75em;
  color: #f59e0b;
  font-weight: 600;
}

.player-role {
  font-size: 1.5em;
}

.actions {
  margin-bottom: 32px;
}

.host-actions {
  display: flex;
  flex-direction: column;
  gap: 12px;
  align-items: center;
}

.location-input {
  width: 100%;
  max-width: 400px;
  padding: 12px;
  border: 2px solid #e5e7eb;
  border-radius: 8px;
  font-size: 1em;
}

.location-input:focus {
  outline: none;
  border-color: #667eea;
}

.start-btn {
  padding: 16px 32px;
  font-size: 1.1em;
  max-width: 400px;
}

.warning {
  color: #f59e0b;
  margin: 8px 0 0 0;
  font-size: 0.9em;
}

.waiting-message {
  text-align: center;
  padding: 24px;
  color: #666;
}

.game-info {
  text-align: center;
  padding: 24px;
}

.game-started {
  color: #10b981;
  font-weight: 600;
  font-size: 1.1em;
}

.share-section {
  padding: 24px;
  background: #f9fafb;
  border-radius: 8px;
  text-align: center;
}

.share-section p {
  margin: 0 0 12px 0;
  color: #666;
}

.share-link {
  display: flex;
  gap: 8px;
  margin-bottom: 12px;
}

.link-input {
  flex: 1;
  padding: 12px;
  border: 2px solid #e5e7eb;
  border-radius: 8px;
  font-size: 0.9em;
  background: white;
}

.share-code {
  color: #333;
  font-size: 1.1em;
}

.share-code strong {
  color: #667eea;
  font-size: 1.2em;
  letter-spacing: 2px;
}

.error-message {
  background: #fee2e2;
  color: #991b1b;
  padding: 12px;
  border-radius: 8px;
  margin-top: 16px;
}

.btn-primary {
  background: #667eea;
  color: white;
  border: none;
  padding: 12px 24px;
  border-radius: 8px;
  cursor: pointer;
  font-size: 1em;
  font-weight: 600;
  transition: background 0.2s;
}

.btn-primary:hover:not(:disabled) {
  background: #5568d3;
}

.btn-primary:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.btn-secondary {
  background: #6b7280;
  color: white;
  border: none;
  padding: 12px 24px;
  border-radius: 8px;
  cursor: pointer;
  font-size: 1em;
  font-weight: 600;
  white-space: nowrap;
  transition: background 0.2s;
}

.btn-secondary:hover {
  background: #4b5563;
}

.characters-section {
  margin-top: 32px;
  padding-top: 32px;
  border-top: 2px solid #e5e7eb;
}
</style>

