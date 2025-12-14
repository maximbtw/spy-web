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
                  @keyup.enter="handleJoin(joinCode)"
                  placeholder="Room code"
                  class="code-input"
                  maxlength="6"
                  style="text-transform: uppercase;"
              />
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
                    variant="solo"
                    density="compact"/>
              </div>
            </div>

            <div class="modal-actions">
              <v-btn
                  variant="text"
                  class="btn-secondary"
                  @click="showCreateModal = false"
              >
                back
              </v-btn>

              <v-btn
                  class="btn-primary"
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
  await gameStore.joinRoom(shortCode)
  await router.push(`/room/${gameStore.gameRoom?.id}`)
}

</script>

<style scoped>

.modal {
  max-width: 400px;
  width: 100%;
  text-align: center;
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
  color: var(--info-text-color);
  transition: all 0.3s ease;
}

.code-input:focus {
  outline: none;
  animation: box-glow 1.2s ease-in-out infinite alternate;
  border-color: var(--modal-gradient-start);
}

.code-input::placeholder {
  color: var(--info-text-color);
}

.btn-primary {
  width: 100%;
}

/* Settings Panel */
.settings-content {
  margin: 24px 0;
}

.settings-panel h2 {
  color: var(--subtitle-color);
  text-shadow: 0 0 10px var(--title-shadow);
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
  color: var(--subtitle-color);
  font-size: 0.9em;
  font-weight: bold;
  text-align: left;
  margin: 8px;
}
</style>