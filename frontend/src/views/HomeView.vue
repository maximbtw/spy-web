<template>
  <div class="container">
    <AppHeader/>
    <div class="modal-overlay">
      <main class="modal">
        <AppTittle class="app-tittle"/>

        <v-expand-transition mode="out-in">

          <div v-if="!showCreateModal" key="menu" class="actions">
            <div class="create-room">
              <v-btn block
                     class="btn-primary"
                     color="primary"
                     prepend-icon="mdi-plus-thick"
                     @click="showCreateModal = true"
              >
                Create Room
              </v-btn>
            </div>

            <div class="divider">or</div>

            <div class="join-room">
              <input
                  v-model="joinCode"
                  @input="onJoinCodeInput"
                  @keyup.enter="isJoinCodeValid && handleJoin(joinCode)"
                  placeholder="Room code"
                  class="code-input"
                  maxlength="6"
                  style="text-transform: uppercase;"
              />
              <v-btn
                  class="join-room-btn"
                  variant="text"
                  icon
                  color="primary"
                  :disabled="!isJoinCodeValid"
                  @click="handleJoin(joinCode)"
              >
                <v-icon size="24">mdi-arrow-right</v-icon>
              </v-btn>
            </div>
          </div>

          <div v-else key="settings" class="settings-panel">
            <h2>Create New Room</h2>
            <div class="settings-content">
              <div class="setting-group">
                <label>Round Duration</label>
                <TimePickerSlider v-model="gameSettings.roundDurationInSeconds" :step="5"/>
              </div>
              <div class="setting-group">
                <label>Number of spies</label>
                <v-number-input
                    class="input-primary"
                    v-model="gameSettings.spiesCount"
                    :reverse="false"
                    controlVariant="stacked"
                    :hideInput="false"
                    :inset="false"
                    :min="1"
                    :max="10"
                    variant="solo"
                    density="compact"/>
              </div>
              <div class="setting-group">
                <label>Votes per player</label>
                <v-number-input
                    class="input-primary"
                    v-model="gameSettings.voteCount"
                    :reverse="false"
                    controlVariant="stacked"
                    :hideInput="false"
                    :inset="false"
                    :min="1"
                    :max="10"
                    variant="solo"
                    density="compact"/>
              </div>
              <div class="setting-group">
                <label>Data Puck</label>
                <v-select
                    class="select-primary"
                    v-model="gameSettings.dataPuck"
                    :items="dataPuckOptions"
                    item-title="title"
                    item-value="value"
                    variant="solo"
                    density="compact"
                    disabled
                />
              </div>
              <div class="setting-group">
                <label>Entities Count</label>
                <v-number-input
                    class="input-primary"
                    v-model.number="gameSettings.totalDataPuckItems"
                    :reverse="false"
                    controlVariant="stacked"
                    :hideInput="false"
                    :inset="false"
                    :min="12"
                    :max="maxDataPuckItems"
                    color="primary"
                    variant="solo"
                    density="compact"/>
              </div>
            </div>

            <div class="modal-actions">
              <v-btn
                  color="secondary"
                  class="btn-secondary"
                  variant="flat"
                  @click="showCreateModal = false"
              >
                back
              </v-btn>

              <v-btn
                  color="primary"
                  class="btn-primary"
                  variant="elevated"
                  @click="handleCreateRoom"
                  :loading="gameStore.loading"
                  :disabled="gameStore.loading"
              >
                Create
              </v-btn>
            </div>
          </div>

        </v-expand-transition>
      </main>
    </div>
  </div>
</template>

<script setup lang="ts">
import {computed, onMounted, ref} from 'vue'
import {useRouter} from 'vue-router'
import {useGameStore} from "../stores/gameStore.ts";
import '../assets/dota2heroes.css'
import {CreateRoomRequest} from "../types/api.ts";
import {GameDataPack, GameDataPackLabels} from "../types/game/gameDataPack.ts";
import AppTittle from "../components/AppTittle.vue";
import AppHeader from "../components/AppHeader.vue";
import TimePickerSlider from "../components/TimePickerSlider.vue";
import {useDataPuckStore} from "../stores/dataPuckStore.ts";

const router = useRouter()
const gameStore = useGameStore()
const dataPuckStore = useDataPuckStore()

const showCreateModal = ref(false)
const joinCode = ref('')

const isJoinCodeValid = computed(() => /^[A-Za-z0-9]{6}$/.test(joinCode.value))

function onJoinCodeInput(e: Event) {
  const target = e.target as HTMLInputElement
  // Маска: только буквы/цифры, верхний регистр, не более 6 символов
  const masked = (target.value || '')
      .toUpperCase()
      .replace(/[^A-Z0-9]/g, '')
      .slice(0, 6)
  if (masked !== target.value) {
    target.value = masked
  }
  joinCode.value = masked
}

const dataPuckOptions = computed(() => {
  return Object.entries(GameDataPackLabels).map(([key, value]) => ({
    value: parseInt(key, 10),
    title: value
  }));
});

const maxDataPuckItems = computed(() => {
  if(gameSettings.value.dataPuck === GameDataPack.DotaHeroes) {
    return dataPuckStore.dota2Heroes.length
  }
  return 1000
});

const gameSettings = ref({
  roundDurationInSeconds: 10 * 60,
  spiesCount: 1,
  voteCount: 1,
  totalDataPuckItems: maxDataPuckItems,
  dataPuck: GameDataPack.DotaHeroes
})

onMounted(async () => {
  await dataPuckStore.loadDota2Heroes()
})

async function handleCreateRoom(): Promise<void> {
  const request: CreateRoomRequest = {
    roundDurationInSeconds: gameSettings.value.roundDurationInSeconds,
    spiesCount: gameSettings.value.spiesCount,
    voteCount: gameSettings.value.voteCount,
    totalDataPuckItems: gameSettings.value.totalDataPuckItems,
    dataPuck: gameSettings.value.dataPuck
  };

  await gameStore.createRoom(request)
  showCreateModal.value = false
  await router.push(`/room/${gameStore.gameRoom?.id}`)
}

async function handleJoin(shortCode: string): Promise<void> {
  if (!/^[A-Za-z0-9]{6}$/.test(shortCode)) return
  await gameStore.joinRoom(shortCode)
  await router.push(`/room/${gameStore.gameRoom?.id}`)
}

</script>

<style scoped>

.modal {
  max-width: 400px;
  width: 100%;
  text-align: center;
  padding-bottom: 10px !important;
}

.settings-panel {
  animation: fadeIn 0.5s ease;
  width: 100%;
}

@keyframes fadeIn {
  from {
    opacity: 0;
    transform: translateY(-10px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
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

.create-room{
  width: 100%;
}

.join-room {
  display: flex;
  flex-direction: column;
  align-content: center;
  justify-content: center;
  align-items: center;
  gap: 5px;
}

.join-room-btn{
  background: transparent;
  align-self: center;
}

.divider {
  font-size: 1.1em;
  font-weight: 700;
  opacity: 0.3;
}

.code-input {
  flex: 1;
  padding: 12px;
  background: rgb(var(--v-theme-background));
  border: 2px solid rgb(var(--v-theme-border));
  border-radius: 8px;
  font-size: 14px;
  text-align: center;
  letter-spacing: 4px;
  font-weight: 600;
  transition: all 0.3s ease;
}
.code-input:focus {
  outline: none;
  animation: box-glow-primary 1.2s ease-in-out infinite alternate;
  border-color: rgb(var(--v-theme-primary));
}


.btn-primary {
  width: 100%;
}

/* Settings Panel */
.settings-content {
  margin: 24px 0;
}

.settings-panel h2 {
  font-size: 1.8em;
  font-weight: 700;
}

.modal-actions {
  display: flex;
  gap: 12px;
  margin-top: 36px;
}

.modal-actions .btn-primary,
.modal-actions .btn-secondary {
  flex: 1;
}

.setting-group {
  display: block;
  text-align: initial;
}

.setting-group label {
  font-size: 0.9em;
  font-weight: bold;
  text-align: left;
  margin: 8px;
}
</style>