<template>
  <div v-if="viewModal.isVoting" class="modal-overlay">
    <div class="modal">
      <h2 class="modal-title">
        Accused player:
        <span class="player-nick">{{ viewModal.accusedPlayer?.username }}</span>
      </h2>

      <div v-if="viewModal.accusedPlayer?.userId === viewModal.me.userId">
        Players are voting about you.
      </div>

      <div v-else-if="!viewModal.meVoted" class="modal-actions">
        <v-btn class="btn-secondary" variant="flat" @click="handleDisagree">Reject</v-btn>
        <v-btn class="btn-primary" variant="elevated" @click="handleAccuse">Accuse</v-btn>
      </div>

      <div v-else>
        Your vote has been submitted!
      </div>
    </div>
  </div>
</template>


<script setup lang="ts">

import {useGameViewModel} from "../../../viewModels/gameViewModel.ts";
import {useGameStore} from "../../../stores/gameStore.ts";

const viewModal = useGameViewModel();
const gameStore = useGameStore();

async function handleAccuse() {
  await gameStore.vote(true)
}

async function handleDisagree() {
  await gameStore.vote(false)
}
</script>

<style scoped>
.modal-overlay {
  background-color: rgba(0, 0, 0, 0.85);
  z-index: 9999;
}

.modal{
  min-width: 300px;
  min-height: 300px;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
}

.modal-title {
  font-size: 1.5rem;
  text-transform: uppercase;
  margin-bottom: 20px;
  padding: 5px 10px;
  color: rgb(var(--v-theme-tittle));
  border-bottom: 2px solid rgb(var(--v-theme-primary));
}

.player-nick {
  color: rgb(var(--v-theme-primary));
  font-size: 1.5rem;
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
</style>