<template>
  <div v-if="!loadingStore.isAnyLoading" class="container">
    <AppHeader/>
    <div v-if="viewModel.game && viewModel.me" class="game-container">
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

    <div v-else class="game-container">
      <h1>{{$t('game.notFound')}}</h1>
      <v-btn @click="handleBack" color="primary" variant="elevated">{{$t('game.goHome')}}</v-btn>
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
import {useLoadingStore} from "../stores/loadingStore.ts";

const route = useRoute()

const gameStore = useGameStore()
const loadingStore = useLoadingStore()

const viewModel = useGameViewModel();

onMounted(async () => {
  const gameId = route.params.id as string
  await gameStore.joinGame(null, gameId)
})

onUnmounted(async () =>{
  await gameStore.disconnect();
})

async function handleBack(){
  await gameStore.leaveGame();
}

</script>

<style scoped>

.game-container{
  min-height: calc(100vh - var(--header-height));
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
}

.game-container h1{
  font-size: 1.5rem;
  text-transform: uppercase;
  margin-bottom: 20px;
  padding: 5px 10px;
  color: rgb(var(--v-theme-tittle));
  border-bottom: 2px solid rgb(var(--v-theme-primary));
}
</style>

