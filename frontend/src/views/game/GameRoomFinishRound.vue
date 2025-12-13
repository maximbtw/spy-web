<template>
  <div class="modal-overlay">
    <main class="modal">

      <h1 class="summary-title">ROUND CONCLUDED</h1>

      <div class="players-container">
        <div class="player-wrapper"
             v-for="player in viewModel.players"
             :key="player.userId">

          <PlayerCard class="player-card" :player="player"/>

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
        <v-btn class="btn-secondary" @click="handleCancel" variant="tonal">Finish Game</v-btn>
        <v-btn class="btn-primary" @click="handleStartRound" color="success" variant="flat">Continue</v-btn>
      </div>

    </main>
  </div>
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
/* ========================================================================
   GLOBAL WRAPPER AND DIMMING (OVERLAY)
   ======================================================================== */
.modal {
  display: flex;
  flex-direction: column;
  gap: 30px;
  width: 90%;
  max-width: 900px;
}

.summary-title {
  color: var(--title-color);
  text-align: center;
  font-size: 2.5rem;
  font-weight: 800;
  text-transform: uppercase;
  letter-spacing: 2px;
  text-shadow: 0 0 10px rgba(255, 255, 255, 0.1);
}

/* ========================================================================
   1. PLAYER CONTAINERS
   ======================================================================== */
.players-container {
  display: flex;
  gap: 20px;
  justify-content: center;
  padding: 10px 0;
}

.player-wrapper {
  display: flex;
  flex-direction: column;
  align-items: center;
  border: 2px solid var(--modal-border);
  border-radius: 12px;
  padding: 12px;
  width: 200px;
  background: var(--bg-gradient-start);
  box-shadow: 0 0 15px rgba(0, 0, 0, 0.5);
  transition: all .2s ease;
}

.player-wrapper:hover {
  transform: scale(1.02);
  border-color: var(--primary-color);
  box-shadow: 0 0 20px rgba(255, 74, 74, 0.3);
}

/* ========================================================================
   2. SCORE DELTA
   ======================================================================== */
.score-delta {
  margin-top: 0;
  padding: 8px 12px;
  border-radius: 8px;
  border: 1px solid rgba(255, 255, 255, 0.1);

  background: rgba(255, 255, 255, 0.08);
  font-size: 15px;
  font-weight: 600;

  display: flex;
  align-items: center;
  gap: 8px;
  justify-content: center;
}

.score-delta .old {
  opacity: 0.6;
}

.score-delta .arrow {
  opacity: 0.4;
}

.score-delta .new {
  color: var(--title-color);
  font-weight: 800;
  font-size: 1.1em;
}

/* Score change (Delta) */
.score-delta .delta {
  margin-left: 8px;
  font-size: 1.1em;
  font-weight: 800;
}

.score-delta .positive {
  color: var(--agility-color);
  text-shadow: 0 0 6px #00ff0070;
}

.score-delta .negative {
  color: var(--primary-color);
  text-shadow: 0 0 6px #ff000070;
}

/* ========================================================================
   3. BUTTONS (BUTTON GROUP)
   ======================================================================== */
.button-group {
  display: flex;
  gap: 20px;
  justify-content: center;
  padding-top: 10px;
}

</style>