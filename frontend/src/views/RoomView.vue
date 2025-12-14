<template>
  <div class="container">
    <AppHeader/>
    <div v-if="!viewModel?.game" class="not-found-container">
      <h1>Room not found</h1>
      <v-btn @click="$router.push('/rooms')" color="primary" variant="elevated">Go to Rooms</v-btn>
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
import { onMounted, onUnmounted} from 'vue'
import {useRoute} from 'vue-router'
import {useGameStore} from '../stores/gameStore.ts'
import GameRoomWaiting from "./game/GameRoomWaiting.vue";
import GameRoomFinishRound from "./game/GameRoomFinishRound.vue";
import GameRoomPlay from "./game/GameRoomPlay.vue";
import GameRoomFinish from "./game/GameRoomFinish.vue";
import '../assets/dota2heroes.css'
import {useGameViewModel} from "../viewModels/gameViewModel.ts";
import AppHeader from "../components/AppHeader.vue";

const route = useRoute()

const gameStore = useGameStore()
const viewModel = useGameViewModel();

onMounted(async () => {
  const roomId = route.params.id as string
  await gameStore.joinRoom(null, roomId)

})


onUnmounted(async () => {
  await gameStore.leaveRoom()
})

</script>

<style scoped>

.not-found-container{
  position: fixed;
  inset: 0;
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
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

