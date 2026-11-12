<template>
  <div class="container">
    <AppHeader/>
    <div class="modal-overlay">
      <main class="modal">
        <AppTittle class="app-tittle"/>

        <v-expand-transition mode="out-in">

          <div v-if="!showCreateModal" key="menu" class="actions">
            <div class="create-game">
              <v-btn block
                     class="btn-primary"
                     color="primary"
                     prepend-icon="mdi-plus-thick"
                     @click="showCreateModal = true"
              >
                {{$t('home.createGame')}}
              </v-btn>
            </div>

            <div class="divider">{{$t('common.or')}}</div>

            <div class="join-game">
              <input
                  v-model="joinCode"
                  class="code-input"
                  maxlength="6"
                  :placeholder="$t('home.gameCodePlaceholder')"
                  style="text-transform: uppercase;"
                  id="joinCodeInput"
                  @input="onJoinCodeInput"
                  @keyup.enter="isJoinCodeValid && handleJoin(joinCode)"
              />
              <v-btn
                  :disabled="!isJoinCodeValid"
                  class="join-game-btn"
                  color="primary"
                  icon
                  variant="text"
                  @click="handleJoin(joinCode)"
              >
                <v-icon size="24">mdi-arrow-right</v-icon>
              </v-btn>
            </div>
          </div>

          <div v-else key="settings" class="settings-panel">
            <h2>{{$t('home.settingsTitle')}}</h2>
            <div class="settings-content">
              <div class="setting-group">
                <label id="roundDurationInSecondsLabel">{{$t('home.roundDuration')}}</label>
                <TimePickerSlider
                    v-model="gameSettings.roundDurationInSeconds"
                    :step="5"
                    :aria-labelledby="'roundDurationInSecondsLabel'"
                />
              </div>
              <div class="setting-group">
                <label id="spiesCountLabel">{{$t('home.spiesCount')}}</label>
                <v-number-input
                    v-model="gameSettings.spiesCount"
                    :max="10"
                    :min="1"
                    class="input-primary"
                    controlVariant="stacked"
                    density="compact"
                    variant="solo"
                    :aria-labelledby="'spiesCountLabel'"
                />
              </div>
              <div class="setting-group">
                <label id="voteCountLabel">{{$t('home.voteCount')}}</label>
                <v-number-input
                    v-model="gameSettings.voteCount"
                    :max="10"
                    :min="1"
                    class="input-primary"
                    controlVariant="stacked"
                    density="compact"
                    variant="solo"
                    :aria-labelledby="'voteCountLabel'"
                />
              </div>
              <div class="setting-group">
                <label id="dataPuckLabel">{{$t('home.dataPuck')}}</label>
                <v-select
                    v-model="gameSettings.dataPuck"
                    :items="dataPuckOptions"
                    class="select-primary"
                    density="compact"
                    item-title="title"
                    item-value="value"
                    variant="solo"
                    :aria-labelledby="'dataPuckLabel'"
                    disabled
                />
              </div>
              <div class="setting-group">
                <label id="maxDataPuckItemsLabel" >{{$t('home.entitiesCount')}}</label>
                <v-number-input
                    v-model="gameSettings.totalDataPuckItems"
                    :max="maxDataPuckItems"
                    :min="12"
                    :step="1"
                    class="input-primary"
                    color="primary"
                    controlVariant="stacked"
                    density="compact"
                    variant="solo"
                    :aria-labelledby="'maxDataPuckItemsLabel'"
                />
              </div>
            </div>

            <div class="modal-actions">
              <v-btn
                  class="btn-secondary"
                  color="secondary"
                  variant="flat"
                  @click="showCreateModal = false"
              >
                {{$t('common.back')}}
              </v-btn>

              <v-btn
                  class="btn-primary"
                  color="primary"
                  variant="elevated"
                  @click="handleCreateGame"
              >
                {{$t('common.create')}}
              </v-btn>
            </div>
          </div>

        </v-expand-transition>
      </main>
    </div>
  </div>
</template>

<script lang="ts" setup>
import {computed, onMounted, ref, watch} from 'vue'
import {useGameStore} from "../stores/gameStore.ts";
import '../assets/dota2heroes.css'
import {CreateGameRequest} from "../types/api.ts";
import {GameDataPack, GameDataPackLabels} from "../types/game/gameDataPack.ts";
import AppTittle from "../components/AppTittle.vue";
import AppHeader from "../components/AppHeader.vue";
import TimePickerSlider from "../components/TimePickerSlider.vue";
import {useDataPuckStore} from "../stores/dataPuckStore.ts";

const gameStore = useGameStore()
const dataPuckStore = useDataPuckStore()

const showCreateModal = ref(false)
const joinCode = ref('')

const isJoinCodeValid = computed(() => /^[A-Za-z0-9]{6}$/.test(joinCode.value))

function onJoinCodeInput(e: Event) {
  const target = e.target as HTMLInputElement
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
  if (gameSettings.value.dataPuck === GameDataPack.DotaHeroes) {
    return dataPuckStore.dota2Heroes.length || 120
  }
  return 1000
});

const gameSettings = ref({
  roundDurationInSeconds: 10 * 60,
  spiesCount: 1,
  voteCount: 1,
  totalDataPuckItems: 12, // Начальное значение
  dataPuck: GameDataPack.DotaHeroes
})

watch(maxDataPuckItems, (newMax) => {
  if (gameSettings.value.totalDataPuckItems > newMax) {
    gameSettings.value.totalDataPuckItems = newMax;
  }
}, { immediate: true });

onMounted(async () => {
  await dataPuckStore.loadDota2Heroes()
  gameSettings.value.totalDataPuckItems = maxDataPuckItems.value;
})

async function handleCreateGame(): Promise<void> {
  const request: CreateGameRequest = {
    roundDurationInSeconds: gameSettings.value.roundDurationInSeconds,
    spiesCount: gameSettings.value.spiesCount,
    voteCount: gameSettings.value.voteCount,
    totalDataPuckItems: gameSettings.value.totalDataPuckItems,
    dataPuck: gameSettings.value.dataPuck
  };

  if (await gameStore.createGame(request)) showCreateModal.value = false
}

async function handleJoin(shortCode: string): Promise<void> {
  await gameStore.joinGame(shortCode)
}
</script>

<style scoped>
.modal {
  max-width: 400px;
  min-width: 200px;
  width: 100%;
  text-align: center;
  padding-bottom: 10px !important;
}
.settings-panel {
  animation: fadeIn 0.5s ease;
  width: 100%;
}
@keyframes fadeIn {
  from { opacity: 0; transform: translateY(-10px); }
  to { opacity: 1; transform: translateY(0); }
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

.create-game{
  width: 100%;
}

.join-game {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 5px;
}

.join-game-btn{
  background: transparent;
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

.modal-actions .btn-primary, .modal-actions .btn-secondary {
  flex: 1;
}

.setting-group {
  display: block;
  text-align: initial;
}

.setting-group label {
  font-size: 0.9em;
  font-weight: bold;
  margin: 8px;
  display: block;
}
</style>