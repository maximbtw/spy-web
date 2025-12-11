<template>
  <div v-if="viewModal.isVoting" class="modal-overlay">
    <div class="vote-modal">
      <h2>
        Accused player:
        <span class="player-nick">{{ viewModal.accusedPlayer?.username }}</span>
      </h2>

      <div v-if="viewModal.accusedPlayer?.userId === viewModal.me.userId">
        Players are voting about you.
      </div>

      <div v-else-if="!viewModal.meVoted" class="modal-actions">
        <button @click="handleDisagree" class="btn-secondary">
          Reject accusation
        </button>
        <button @click="handleAccuse" class="btn-primary">
          Accuse
        </button>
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
.vote-modal {
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  background: linear-gradient(145deg, var(--modal-gradient-start) 0%, var(--modal-gradient-end) 100%);
  border: 2px solid var(--modal-border);
  border-radius: 12px;
  width: 500px;
  box-shadow: 0 20px 60px var(--modal-shadow), 0 0 40px var(--modal-shadow-inner);
  padding-right: 32px;
  padding-left: 32px;
  padding-bottom: 32px;
  min-height: 300px;
}

.vote-modal h2 {
  font-size: 1.8em;
  font-weight: 700;
  color: var(--title-color, #fff);
  text-align: center;
  margin-bottom: 20px;
  text-shadow: 0 0 8px rgba(0,0,0,0.5);
}

.vote-modal div {
  font-size: 1em;
  color: var(--title-color, #eee);
  line-height: 1.4;
  text-align: center;
  margin-top: 12px;
}

.player-nick {
  color: #ff5555;
  font-weight: 700;
  text-shadow: 0 0 6px rgba(255, 85, 85, 0.7);
  animation: glow 1.5s infinite alternate;
}

@keyframes glow {
  from {
    text-shadow: 0 0 6px rgba(255, 85, 85, 0.7), 0 0 10px rgba(255, 85, 85, 0.5);
  }
  to {
    text-shadow: 0 0 10px rgba(255, 85, 85, 1), 0 0 20px rgba(255, 85, 85, 0.7);
  }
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