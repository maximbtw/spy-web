<template>
  <div v-if="viewModal.isVoting" class="modal-overlay">
    <div class="vote-modal">
      <h2>Voting is underway</h2>

      <div v-if="viewModal.me.isSpy">

      </div>
      <div v-else-if="!viewModal.meVoted" class="modal-actions">
        <button @click="handleDisagree" class="btn-secondary">
          Reject
        </button>
        <button @click="handleAccuse" class="btn-primary">
          Accuse
        </button>
      </div>
      <div v-else>
        You voted!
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
.vote-modal {
  background: linear-gradient(145deg, var(--modal-gradient-start) 0%, var(--modal-gradient-end) 100%);
  border: 2px solid var(--modal-border);
  padding: 32px;
  border-radius: 12px;
  width: 500px;
  box-shadow: 0 20px 60px var(--modal-shadow), 0 0 40px var(--modal-shadow-inner);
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