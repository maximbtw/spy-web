<template>
  <div class="rooms-container">
    <div class="content-wrapper">
      <main class="main-content">
      <h1>SPY <img :src="spyLogo" alt="spy logo" class="spy-logo"> GAME</h1>

      <div class="actions">
        <div class="create-room">
          <button @click="showCreateModal = true" class="btn-primary">
            ➕ Create Room
          </button>
        </div>

        <div class="divider">or</div>

        <div class="join-room">
          <input
              v-model="joinCode"
              @keyup.enter="handleJoin(joinCode)"
              placeholder="Room code"
              class="code-input"
              maxlength="6"
              style="text-transform: uppercase;"
          />
        </div>
      </div>


      <div v-if="showCreateModal" class="modal-overlay" @click="showCreateModal = false">
        <div class="modal" @click.stop>
          <h2>Create New Room</h2>
          <div class="settings-content">
            <div class="setting-group">
              <label>Round Duration (seconds)</label>
              <input v-model.number="gameSettings.roundDurationInSeconds" type="number" min="30" max="600" />
            </div>
            <div class="setting-group">
              <label>Spies Count</label>
              <input v-model.number="gameSettings.spiesCount" type="number" min="1" max="5" />
            </div>
            <div class="setting-group">
              <label>Vote Count</label>
              <input v-model.number="gameSettings.voteCount" type="number" min="1" max="10" />
            </div>
          </div>
          <div class="modal-actions">
            <button @click="handleCreateRoom" class="btn-primary" :disabled="gameStore.loading">
              Create
            </button>
            <button @click="showCreateModal = false" class="btn-secondary">Cancel</button>
          </div>
        </div>
      </div>

    </main>
    </div>

    <header class="header">
      <div class="user-info">
        <img :src="authStore.user!.avatarUrl" :alt="authStore.user!.username" class="avatar"/>
        <span>{{ authStore.user?.username }}</span>
      </div>
      <button @click="handleLogout" class="logout-btn" title="Logout">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"
             stroke-linecap="round" stroke-linejoin="round">
          <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"></path>
          <polyline points="16 17 21 12 16 7"></polyline>
          <line x1="21" y1="12" x2="9" y2="12"></line>
        </svg>
      </button>
    </header>
  </div>
</template>

<script setup lang="ts">
import {ref} from 'vue'
import {useRouter} from 'vue-router'
import {useAuthStore} from '../stores/authStore.ts'
import {useGameStore} from "../stores/gameStore.ts";
import '../assets/dota2heroes.css'
import spyLogo from '../assets/spy-logo.png'
import {CreateRoomRequest} from "../types/api.ts";
import {GameDataPack} from "../types/game/gameDataPack.ts";

const router = useRouter()
const authStore = useAuthStore()
const gameStore = useGameStore()

const showCreateModal = ref(false)
const joinCode = ref('')

const gameSettings = ref({
  roundDurationInSeconds: 10 * 60,
  spiesCount: 1,
  voteCount: 1
})

async function handleCreateRoom(): Promise<void> {
  const request: CreateRoomRequest = {
    roundDurationInSeconds: gameSettings.value.roundDurationInSeconds,
    spiesCount: gameSettings.value.spiesCount,
    voteCount: gameSettings.value.voteCount,
    totalDataPuckItems: null,
    dataPuck: GameDataPack.DotaHeroes
  };

  await gameStore.createRoom(request)
  showCreateModal.value = false
  await router.push(`/room/${gameStore.gameRoom?.id}`)
}

async function handleJoin(shortCode: string): Promise<void> {
  await gameStore.joinRoom(shortCode)
  await router.push(`/room/${gameStore.gameRoom?.id}`)
}

function handleLogout(): void {
  authStore.logout()
}
</script>

<style scoped>
.rooms-container {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, var(--dota-bg-gradient-start) 0%, #1f1f1f 25%, var(--dota-bg-gradient-mid) 50%, #262626 75%, var(--dota-bg-gradient-end) 100%);
  padding: 20px;
  position: relative;
}

.content-wrapper {
  display: flex;
  gap: 20px;
  justify-content: center;
  width: 100%;
  position: relative;
}

.header {
  display: flex;
  justify-content: center;
  align-items: center;
  position: relative;
  z-index: 100;
  gap: 12px;
  max-width: 400px;
  width: 100%;
  margin-top: 16px;
  z-index: 0;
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
  width: 400px;
  background: linear-gradient(145deg, var(--dota-card-gradient-start) 0%, var(--dota-card-gradient-end) 100%);
  border: 2px solid var(--dota-card-border);
  padding: 24px 48px 48px 48px;
  border-radius: 12px;
  box-shadow: 0 20px 60px var(--dota-card-shadow), 0 0 40px var(--dota-card-shadow-inner);
  position: relative;
  z-index: 1;
  text-align: center;
  flex-shrink: 0;
}

h1 {
  margin: 0 0 32px 0;
  color: var(--dota-title-color);
  text-align: center;
  font-size: 2.5em;
  text-shadow: 0 0 15px var(--dota-title-shadow), 0 2px 4px rgba(0, 0, 0, 0.6);
  font-weight: 700;
  letter-spacing: 2px;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 4px;
}

.spy-logo {
  height: 1em;
  width: auto;
  display: inline-block;
  filter: brightness(60%) saturate(100%) invert(100%) sepia(50%) saturate(100%) hue-rotate(330deg);
  user-select: none;
  -webkit-user-select: none;
  -moz-user-select: none;
  -ms-user-select: none;
  pointer-events: none;
}

.actions {
  display: flex;
  flex-direction: column;
  gap: 16px;
  align-items: center;
}

.create-room,
.join-room {
  width: 100%;
}

.join-room {
  width: 100%;
}

.divider {
  font-size: 1.1em;
  color: var(--dota-info-text-color);
  font-weight: 700;
  opacity: 0.3;
}

.code-input {
  flex: 1;
  padding: 12px;
  background: var(--dota-scroll-bg-gradient-start);
  border: 2px solid var(--dota-scroll-border);
  border-radius: 8px;
  font-size: 14px;
  text-align: center;
  letter-spacing: 4px;
  font-weight: 600;
  color: var(--dota-subtitle-color);
  transition: all 0.3s ease;
}

.code-input:focus {
  outline: none;
  border-color: #5865F2;
  box-shadow: 0 0 12px rgba(88, 101, 242, 0.2);
}

.code-input::placeholder {
  color: var(--dota-info-text-color);
}

.btn-primary {
  width: 100%;
}

.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.7);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 2000;
}

.modal {
  background: linear-gradient(145deg, var(--dota-card-gradient-start) 0%, var(--dota-card-gradient-end) 100%);
  border: 2px solid var(--dota-card-border);
  padding: 32px;
  border-radius: 12px;
  width: 500px;
  box-shadow: 0 20px 60px var(--dota-card-shadow), 0 0 40px var(--dota-card-shadow-inner);
}

.settings-content {
  margin: 24px 0;
}

.modal h2 {
  margin: 0px;
  color: var(--dota-title-color);
  text-shadow: 0 0 10px var(--dota-title-shadow);
  font-size: 1.8em;
  font-weight: 700;
}

.modal-actions {
  display: flex;
  gap: 8px;
  margin-top: 36px;
}

.modal-actions .btn-primary,
.modal-actions .btn-secondary {
  flex: 1;
}

.setting-group {
  display: block;
  margin-bottom: 8px;
  text-align: initial;
}

.setting-group label {
  color: var(--dota-subtitle-color);
  font-size: 0.9em;
  font-weight: 600;
  text-align: left;
  margin: 8px;
}

.setting-group input {
  padding: 8px 12px;
  background: var(--dota-scroll-bg-gradient-start);
  border: 2px solid var(--dota-scroll-border);
  border-radius: 6px;
  color: var(--dota-subtitle-color);
  font-size: 0.9em;
  transition: all 0.3s ease;
}

.setting-group input:focus {
  outline: none;
  border-color: #5865F2;
  box-shadow: 0 0 12px rgba(88, 101, 242, 0.2);
}

.setting-group input::-webkit-outer-spin-button,
.setting-group input::-webkit-inner-spin-button {
  -webkit-appearance: none;
  margin: 0;
}

.setting-group input[type=number] {
  -moz-appearance: textfield;
}
</style>
