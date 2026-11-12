<template>
  <div v-if="viewModel.isVoting" class="modal-overlay">
    <div class="modal">
      <h2 class="modal-title">
        {{$t('game.accusedPlayer')}}
        <span class="player-nick">{{ viewModel.accusedPlayer?.username }}</span>
      </h2>

      <!-- Timer -->
      <div class="vote-timer">
        <GameTimer
            :left-seconds="viewModel.voteTimer.leftSeconds"
            :total-seconds="viewModel.voteTimer.totalSeconds"
        />
      </div>

      <!-- Votes progress -->
      <div class="vote-progress">
        <div class="vote-row">
          <div class="vote-header">
            <span>{{$t('game.accused')}}</span>
            <span>{{ viewModel.vote?.agreeingUserIds.length }} / {{ viewModel.maxVoteAgreeingCount }}</span>
          </div>
          <v-progress-linear
              :model-value="(viewModel.vote?.agreeingUserIds.length! / viewModel.maxVoteAgreeingCount) * 100"
              height="8"
              rounded
              color="primary"
          />
        </div>

        <div class="vote-row">
          <div class="vote-header">
            <span>{{$t('game.rejected')}}</span>
            <span>{{ viewModel.vote?.disagreeingUserIds.length }} / {{ viewModel.maxVoteDisagreeingCount }}</span>
          </div>
          <v-progress-linear
              :model-value="(viewModel.vote?.disagreeingUserIds.length! / viewModel.maxVoteDisagreeingCount!) * 100"
              height="8"
              rounded
              color="error"
          />
        </div>
      </div>

      <div v-if="viewModel.accusedPlayer?.userId === viewModel.me?.userId">
        {{$t('game.votingAboutYou')}}
      </div>

      <div v-else-if="!viewModel.meVoted" class="modal-actions">
        <v-btn class="btn-secondary" variant="flat" @click="handleDisagree">{{$t('game.reject')}}</v-btn>
        <v-btn class="btn-primary" variant="elevated" @click="handleAccuse">{{$t('game.accuse')}}</v-btn>
      </div>

      <div v-else>
        {{$t('game.voteSubmitted')}}
      </div>
    </div>
  </div>
</template>


<script setup lang="ts">

import {useGameViewModel} from "../../../viewModels/gameViewModel.ts";
import {useGameStore} from "../../../stores/gameStore.ts";
import GameTimer from "../../../components/GameTimer.vue";

const viewModel = useGameViewModel();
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
  justify-content: center;
  margin-bottom: 16px;
}

</style>