<template>
  <div class="container">
    <AppHeader/>
    <div v-if="gameStore.isLoading" class="full-loading">
      <v-progress-circular
          indeterminate
          color="primary"
          size="48"
      ></v-progress-circular>
    </div>

    <div v-else-if="viewModel.game" class="not-found-container">
      <div v-if="viewModel.isWaiting">
        <GameViewWaitingState></GameViewWaitingState>
      </div>
      <div v-else-if="viewModel.isInProgress">
        <GameViewPlayState></GameViewPlayState>
      </div>
      <div v-else-if="viewModel.isRoundFinished">
        <GameViewFinishRoundState></GameViewFinishRoundState>
      </div>
      <SpyGameChat/>
    </div>

    <div v-else class="not-found-container">
      <h1>Room not found</h1>
      <v-btn @click="handleBack" color="primary" variant="elevated">Go to Rooms</v-btn>
    </div>
  </div>
</template>

<script setup lang="ts">
import {onMounted, onUnmounted} from 'vue'
import {useRoute} from 'vue-router'
import {useGameStore} from '../stores/gameStore.ts'
import GameViewWaitingState from "./game/GameViewWaitingState.vue";
import GameViewFinishRoundState from "./game/GameViewFinishRoundState.vue";
import GameViewPlayState from "./game/GameViewPlayState.vue";
import '../assets/dota2heroes.css'
import {useGameViewModel} from "../viewModels/gameViewModel.ts";
import AppHeader from "../components/AppHeader.vue";
import SpyGameChat from "../components/chat/SpyGameChat.vue";

const route = useRoute()

const gameStore = useGameStore()
const viewModel = useGameViewModel();

onMounted(async () => {
  const roomId = route.params.id as string
  await gameStore.joinRoom(null, roomId)
})

onUnmounted(async () =>{
  await gameStore.disconnect();
})

async function handleBack(){
  await gameStore.leaveRoom();
}

</script>

<style scoped>
.full-loading {
  position: fixed;
  inset: 0;
  display: flex;
  justify-content: center;
  align-items: center;
}

.not-found-container{
  min-height: calc(100vh - var(--header-height));
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
}

.not-found-container h1{
  font-size: 1.5rem;
  text-transform: uppercase;
  margin-bottom: 20px;
  padding: 5px 10px;
  color: rgb(var(--v-theme-tittle));
  border-bottom: 2px solid rgb(var(--v-theme-primary));
}
</style>

