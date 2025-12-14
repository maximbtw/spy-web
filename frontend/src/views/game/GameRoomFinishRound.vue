<template>
  <div class="modal-overlay">
    <main class="modal">

      <h1 class="summary-title">{{ viewModel.roundDetails?.resultMessage }}</h1>

      <div class="players-grid">
        <div class="player-card"
             v-for="item in viewModel.roundDetails?.items"
             :key="item.userId">

          <div class="avatar-wrapper">
            <img :src="item.avatarUrl" alt="Avatar" class="avatar-img"/>

            <div class="delta-badge"
                 :class="(item.finalPoints - item.initialPoints) >= 0 ? 'badge-positive' : 'badge-negative'">
              {{ (item.finalPoints - item.initialPoints) >= 0 ? '+' : '' }}
              {{ item.finalPoints - item.initialPoints }}
            </div>
          </div>

          <div class="player-name" :title="item.username">
            {{ item.username }}
          </div>

          <div class="score-progress">
            <div class="score-box old-score">
              <span class="label">Was</span>
              <span class="value">{{ item.initialPoints }}</span>
            </div>

            <div class="score-arrow">
              <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><line x1="5" y1="12" x2="19" y2="12"></line><polyline points="12 5 19 12 12 19"></polyline></svg>
            </div>

            <div class="score-box new-score">
              <span class="label">Now</span>
              <span class="value">{{ item.finalPoints }}</span>
            </div>
          </div>

        </div>
      </div>

      <div class="button-group">
        <v-btn class="btn-secondary" @click="handleCancel" variant="flat">Finish Game</v-btn>
        <v-btn class="btn-primary" @click="handleStartRound" variant="elevated">Continue</v-btn>
      </div>

    </main>
  </div>
</template>

<script setup lang="ts">
import {useGameViewModel} from "../../viewModels/gameViewModel.ts";
import router from "../../router";
import {useGameStore} from "../../stores/gameStore.ts";

const gameStore = useGameStore();
const viewModel = useGameViewModel();

async function handleStartRound(): Promise<void> {
  await gameStore.startRound()
}

async function handleCancel(): Promise<void> {
  await gameStore.leaveRoom()
  await router.push('/rooms')
}
</script>

<style scoped>
.modal {
  display: flex;
  flex-direction: column;
  gap: 25px;
  width: 95%;
  max-width: 1000px;
  align-items: center;
}

.summary-title {
  color: rgb(var(--v-theme-primary));
  border-bottom: 2px solid rgb(var(--v-theme-primary));
  text-transform: uppercase;
  font-size: 2rem;
  letter-spacing: 3px;
  font-weight: 800;
  margin-bottom: 10px;
}

.players-grid {
  display: flex;
  flex-wrap: wrap;
  gap: 24px;
  justify-content: center;
  width: 100%;
  padding: 10px;
}

.player-card {
  display: flex;
  flex-direction: column;
  align-items: center;

  /* Glassmorphism эффект */
  background: rgb(var(--v-theme-background));
  backdrop-filter: blur(10px);
  border: 2px solid rgb(var(--v-theme-border));

  border-radius: 8px;
  padding: 20px 16px;
  width: 220px;
  position: relative;
  transition: transform 0.3s cubic-bezier(0.175, 0.885, 0.32, 1.275), box-shadow 0.3s ease;
}

/* 1. Аватар и Бейдж */
.avatar-wrapper {
  position: relative;
  margin-bottom: 16px;
}

.avatar-img {
  width: 90px;
  height: 90px;
  border-radius: 50%;
  object-fit: cover;
  border: 4px solid rgba(255, 255, 255, 0.1);
  box-shadow: 0 4px 12px rgba(0,0,0,0.3);
}

.delta-badge {
  position: absolute;
  bottom: 0;
  right: -10px;
  padding: 4px 10px;
  border-radius: 20px;
  font-weight: 800;
  font-size: 0.95rem;
}

.badge-positive {
  background: rgb(var(--v-theme-success));
  color: rgb(var(--v-theme-background));
}

.badge-negative {
  background: rgb(var(--v-theme-error));
  color: rgb(var(--v-theme-background));
}

/* 2. Имя */
.player-name {
  font-size: 1.2rem;
  font-weight: 700;
  margin-bottom: 16px;
  text-align: center;
  width: 100%;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

/* 3. Прогресс очков */
.score-progress {
  display: flex;
  align-items: center;
  justify-content: space-between;
  width: 100%;
  padding: 10px;
  border-radius: 12px;
}

.score-box {
  display: flex;
  flex-direction: column;
  align-items: center;
}

.score-box .label {
  font-size: 0.7rem;
  text-transform: uppercase;
  opacity: 0.5;
  margin-bottom: 2px;
  font-weight: 600;
}

.score-box .value {
  font-weight: 700;
  font-variant-numeric: tabular-nums;
}

/* Старые очки */
.old-score .value {
  font-size: 1rem;
  color: rgba(255, 255, 255, 0.6);
  text-decoration: line-through;
  text-decoration-color: rgba(255,255,255,0.3);
}

/* Стрелочка */
.score-arrow {
  color: rgba(255, 255, 255, 0.2);
  display: flex;
}

/* Новые очки */
.new-score .value {
  font-size: 1.3rem;
  color: var(--title-color, #fff);
  text-shadow: 0 0 10px rgba(255, 255, 255, 0.3);
}

/* Кнопки */
.button-group {
  display: flex;
  gap: 20px;
  margin-top: 10px;
}
</style>