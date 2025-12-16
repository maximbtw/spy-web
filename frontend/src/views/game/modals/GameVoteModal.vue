<template>
  <div v-if="viewModal.isVoting" class="modal-overlay">
    <div class="modal">
      <h2 class="modal-title">
        Accused player:
        <span class="player-nick">{{ viewModal.accusedPlayer?.username }}</span>
      </h2>

      <!-- Timer -->
      <div class="vote-timer">
        <span>{{ viewModal.voteTimer.formattedLeft }} / {{ viewModal.voteTimer.formattedTotal }}</span>
        <v-progress-linear
            :model-value="(viewModal.voteTimer.timeLeft / viewModal.voteTimer.totalSeconds) * 100"
            height="10"
            rounded
            :color="voteTimeColor"
        />
      </div>

      <!-- Votes progress -->
      <div class="vote-progress">
        <div class="vote-row">
          <div class="vote-header">
            <span>Accuse</span>
            <span>{{ viewModal.vote?.agreeingUserIds.length }} / {{ viewModal.maxVoteAgreeingCount }}</span>
          </div>
          <v-progress-linear
              :model-value="(viewModal.vote?.agreeingUserIds.length! / viewModal.maxVoteAgreeingCount) * 100"
              height="8"
              rounded
              color="primary"
          />
        </div>

        <div class="vote-row">
          <div class="vote-header">
            <span>Reject</span>
            <span>{{ viewModal.vote?.disagreeingUserIds.length }} / {{ viewModal.maxVoteDisagreeingCount }}</span>
          </div>
          <v-progress-linear
              :model-value="(viewModal.vote?.disagreeingUserIds.length! / viewModal.maxVoteDisagreeingCount!) * 100"
              height="8"
              rounded
              color="error"
          />
        </div>
      </div>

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
import {computed} from "vue";

const viewModal = useGameViewModel();
const gameStore = useGameStore();

async function handleAccuse() {
  await gameStore.vote(true)
}

async function handleDisagree() {
  await gameStore.vote(false)
}

const voteTimeColor = computed(() => {
  const ratio = viewModal.voteTimer.timeLeft / viewModal.voteTimer.totalSeconds;
  if (ratio > 0.5) return 'secondary';
  if (ratio > 0.2) return 'warning';
  return 'error';
});
</script>

<style scoped>
.modal-overlay {
  background-color: rgba(0, 0, 0, 0.85);
  z-index: 9999;
}

.modal {
  min-width: 300px;
  min-height: 450px;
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

.vote-progress {
  display: flex;
  flex-direction: column;
  gap: 14px;
  margin: 20px 0;
}

.vote-row {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.vote-header {
  display: flex;
  justify-content: space-between;
  font-size: 0.9rem;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  opacity: 0.9;
}

.vote-timer {
  display: flex;
  flex-direction: column;
  gap: 6px;
  margin-bottom: 16px;
}

.vote-timer span {
  font-weight: 600;
  font-size: 0.95rem;
  text-align: center;
  color: rgb(var(--v-theme-tittle));
}

.vote-timer .v-progress-linear {
  border-radius: 6px;
  overflow: hidden;
}

</style>