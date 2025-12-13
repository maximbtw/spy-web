<template>
  <div class="container">
    <AppHeader/>
    <div class="modal-overlay">
      <main class="modal">
        <AppTittle class="app-tittle"/>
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
                <input v-model.number="gameSettings.roundDurationInSeconds" type="number" min="30" max="600"/>
              </div>
              <div class="setting-group">
                <label>Spies Count</label>
                <input v-model.number="gameSettings.spiesCount" type="number" min="1" max="5"/>
              </div>
              <div class="setting-group">
                <label>Vote Count</label>
                <input v-model.number="gameSettings.voteCount" type="number" min="1" max="10"/>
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
  </div>
</template>

<script setup lang="ts">
import {ref} from 'vue'
import {useRouter} from 'vue-router'
import {useGameStore} from "../stores/gameStore.ts";
import '../assets/dota2heroes.css'
import {CreateRoomRequest} from "../types/api.ts";
import {GameDataPack} from "../types/game/gameDataPack.ts";
import AppTittle from "../components/AppTittle.vue";
import AppHeader from "../components/AppHeader.vue";

const router = useRouter()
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

</script>

<style scoped>

.modal {
  max-width: 400px;
  text-align: center;
}

.app-tittle {
  margin-bottom: 32px;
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
  color: var(--info-text-color);
  font-weight: 700;
  opacity: 0.3;
}

.code-input {
  flex: 1;
  padding: 12px;
  background: var(--bg-gradient-start);
  border: 2px solid var(--modal-border);
  border-radius: 8px;
  font-size: 14px;
  text-align: center;
  letter-spacing: 4px;
  font-weight: 600;
  color: var(--subtitle-color);
  transition: all 0.3s ease;
}

.code-input:focus {
  outline: none;
  border-color: #5865F2;
  box-shadow: 0 0 12px rgba(88, 101, 242, 0.2);
}

.code-input::placeholder {
  color: var(--info-text-color);
}

.btn-primary {
  width: 100%;
}

.modal {
  background: linear-gradient(145deg, var(--modal-gradient-start) 0%, var(--modal-gradient-end) 100%);
  border: 2px solid var(--modal-border);
  padding: 32px;
  border-radius: 12px;
  width: 500px;
  box-shadow: 0 20px 60px var(--modal-shadow), 0 0 40px var(--modal-shadow-inner);
}

.settings-content {
  margin: 24px 0;
}

.modal h2 {
  margin: 0px;
  color: var(--title-color);
  text-shadow: 0 0 10px var(--title-shadow);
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
  color: var(--subtitle-color);
  font-size: 0.9em;
  font-weight: 600;
  text-align: left;
  margin: 8px;
}

.setting-group input {
  padding: 8px 12px;
  background: var(--bg-gradient-start);
  border: 2px solid var(--modal-border);
  border-radius: 6px;
  color: var(--subtitle-color);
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
