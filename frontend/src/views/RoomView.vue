<template>
  <div class="container">
    <CustomHeader/>

    <div v-if="loading" class="loading">
      <p>Loading...</p>
    </div>

    <div v-else-if="!viewModel?.game" class="error">
      <p>Room not found</p>
      <button @click="$router.push('/rooms')" class="btn-primary">Go to Rooms</button>
    </div>

    <div v-else>
      <div v-if="viewModel.isWaiting">
        <GameRoomWaiting></GameRoomWaiting>
      </div>
      <div v-else-if="viewModel.isInProgress">
        <GameRoomPlay></GameRoomPlay>
      </div>
      <div v-else-if="viewModel.isRoundFinished">
        <GameRoomFinishRound></GameRoomFinishRound>
      </div>
      <div v-else-if="viewModel.isGameFinished">
        <GameRoomFinish></GameRoomFinish>
      </div>
    </div>

  </div>
</template>

<script setup lang="ts">
import {computed, onMounted, onUnmounted} from 'vue'
import {useRoute} from 'vue-router'
import {useGameStore} from '../stores/gameStore.ts'
import GameRoomWaiting from "./game/GameRoomWaiting.vue";
import GameRoomFinishRound from "./game/GameRoomFinishRound.vue";
import GameRoomPlay from "./game/GameRoomPlay.vue";
import GameRoomFinish from "./game/GameRoomFinish.vue";
import '../assets/dota2heroes.css'
import {useGameViewModel} from "../viewModels/gameViewModel.ts";
import CustomHeader from "../components/CustomHeader.vue";
import {useDataPuckStore} from "../stores/dataPuckStore.ts";

const route = useRoute()

const dataPuckStore = useDataPuckStore()
const gameStore = useGameStore()
const viewModel = useGameViewModel();

const loading = computed(() => dataPuckStore.loading || gameStore.loading);

onMounted(async () => {
  const roomId = route.params.id as string
  await gameStore.joinRoom(null, roomId)
})


onUnmounted(async () => {
  await gameStore.leaveRoom()
})

</script>

<style scoped>
.loading, .error {
  text-align: center;
  padding: 48px;
  color: var(--dota-subtitle-color);
}

.error .btn-primary {
  background: linear-gradient(135deg, var(--dota-discord-gradient-start) 0%, var(--dota-discord-gradient-end) 100%);
  color: white;
  border: 2px solid var(--dota-discord-border);
  padding: 12px 24px;
  border-radius: 8px;
  cursor: pointer;
  font-size: 1em;
  font-weight: 600;
  transition: all 0.3s ease;
  box-shadow: 0 4px 15px var(--dota-discord-shadow), inset 0 1px 0 rgba(255, 255, 255, 0.08);
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.4);
  display: inline-block;
  margin-top: 16px;
}

.error .btn-primary:hover {
  background: linear-gradient(135deg, var(--dota-discord-hover-start) 0%, var(--dota-discord-hover-end) 100%);
  border-color: var(--dota-discord-hover-border);
  transform: translateY(-2px);
  box-shadow: 0 6px 20px var(--dota-discord-hover-shadow), inset 0 1px 0 rgba(255, 255, 255, 0.12);
}

</style>

