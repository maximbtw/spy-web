<template>
  <main class="main-content">
    <div class="players-container">
      <div class="player-wrapper"
           v-for="player in viewModel.players"
           :key="player.userId">

        <PlayerCard :player="player"/>

        <div class="score-delta">
          <span class="old">{{ player.points - getDifference(player.userId) }}</span>
          <span class="arrow">→</span>
          <span class="new">{{ player.points }}</span>

          <span
              class="delta"
              :class="getDifference(player.userId) >= 0 ? 'positive' : 'negative'"
          >
          ({{ getDifference(player.userId) >= 0 ? '+' : '' }}{{ getDifference(player.userId) }})
        </span>
        </div>
      </div>
    </div>

    <div class="button-group">
      <button class="btn-secondary" @click="handleCancel">Cancel</button>
      <button class="btn-primary" @click="handleStartRound" :disabled="!viewModel.me!.isHost">Start Game</button>
    </div>
  </main>
</template>

<script setup lang="ts">
import PlayerCard from "../../components/PlayerCard.vue";
import {useGameViewModel} from "../../viewModels/gameViewModel.ts";
import router from "../../router";
import {useGameStore} from "../../stores/gameStore.ts";

const gameStore = useGameStore();
const viewModel = useGameViewModel();

function getDifference(userId: string) {
  const details = viewModel.roundDetails?.items.find(x => x.userId === userId);
  return details!.difference;
}

async function handleStartRound(): Promise<void> {
  await gameStore.startRound()
}

async function handleCancel(): Promise<void> {
  await gameStore.leaveRoom()
  await router.push('/rooms')
}

</script>

<style scoped>
.players-container {
  display: flex;
  flex-wrap: wrap;
  gap: 16px;
}

.player-wrapper {
  border: 1px solid var(--strength-color);
  border-radius: 12px;
  padding: 12px;
  width: 220px;
  display: flex;
  flex-direction: column;
  gap: 8px;

  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.35);
  transition: transform .15s ease, box-shadow .15s ease;
}

.player-wrapper:hover {
  transform: translateY(-2px);
  box-shadow: 0 6px 16px rgba(0, 0, 0, 0.45);
}

.score-delta {
  margin-top: -4px;
  padding: 6px 8px;
  border-radius: 8px;

  background: rgba(255, 255, 255, 0.06);
  font-size: 14px;
  font-weight: 600;

  display: flex;
  align-items: center;
  gap: 6px;
  justify-content: center;
}

.score-delta .old {
  opacity: 0.6;
}

.score-delta .arrow {
  opacity: 0.4;
}

.score-delta .new {
  color: var(--strength-color);
  font-weight: 700;
}

.score-delta .delta {
  margin-left: 4px;
  font-weight: 700;
}

.score-delta .positive {
  color: #4aff4a;
  text-shadow: 0 0 4px #00ff00;
}

.score-delta .negative {
  color: #ff4a4a;
  text-shadow: 0 0 4px #ff0000;
}
</style>
