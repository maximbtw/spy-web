<template>

  <main class="main-content">
    <div class="timer-container">
        <div class="timer-progress" :class="{ 'timer-danger': isDanger }">
          <svg class="progress-ring" viewBox="0 0 120 120">
            <circle class="progress-ring-bg" cx="60" cy="60" r="55" />
            <circle 
              class="progress-ring-fill" 
              cx="60" 
              cy="60" 
              r="55"
              :style="{ strokeDashoffset: progressOffset }"
            />
          </svg>
          <div class="timer-display">
            <div class="time-left">{{ viewModel.formattedRoundTimeLeft }}</div>
            <div class="time-total">/ {{ viewModel.formattedRoundTimeTotal }}</div>
          </div>
        </div>
      </div>

    <div class="info-container">
      <div class="players-container">
        <PlayerCard
            v-for="player in viewModel.players"
            :key="player.userId"
            :player="player"/>
      </div>

      <div v-if="viewModel.me.isSpy">
        Ты шпион!
      </div>
      <div v-else>
        <Dota2HeroListCard
            class="hero-card"
            :key="viewModel.spyTargetDota2Hero.id"
            :item="viewModel.spyTargetDota2Hero"
        />
      </div>

    </div>
    <Dota2HeroList :spy-mode="viewModel.me.isSpy"></Dota2HeroList>
  </main>
</template>

<script setup lang="ts">
import {computed} from "vue";
import {useGameViewModel} from "../../viewModels/gameViewModel.ts";
import Dota2HeroList from "../../components/dota2HeroList/Dota2HeroList.vue";
import PlayerCard from "../../components/PlayerCard.vue";
import Dota2HeroListCard from "../../components/dota2HeroList/Dota2HeroListCard.vue";

const viewModel = useGameViewModel();

// Вычисляем прогресс для кругового прогресс-бара
const progressOffset = computed(() => {
  const totalSeconds = viewModel.game?.settings.roundDurationInSeconds ?? 0;
  const timeLeftSeconds = viewModel.timeLeft ?? 0;
  
  // Прогресс от 0 до 1 (сколько времени осталось / всего времени)
  const progress = totalSeconds > 0 ? 1 - (timeLeftSeconds / totalSeconds) : 0;
  
  // Длина окружности: 2 * π * r = 2 * π * 55 ≈ 345.6
  const circumference = 2 * Math.PI * 55;
  
  // Смещение: progress * circumference (полоса заполняется по мере прохождения времени)
  return progress * circumference;
});

// Проверяем, опасное ли время (<=30 секунд)
const isDanger = computed(() => {
  return viewModel.timeLeft <= 30;
});

</script>

<style scoped>
.main-content {
  display: flex;
  flex-direction: column;
  gap: 20px;
  width: 100%;
  min-height: 100vh;
}

.timer-progress {
  position: relative;
  width: 120px;
  height: 120px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.progress-ring {
  width: 100%;
  height: 100%;
  transform: rotate(-90deg);
  transition: filter 0.3s ease;
}

.timer-progress.timer-danger .progress-ring {
  filter: drop-shadow(0 0 12px rgba(255, 0, 0, 0.6));
}

.progress-ring-bg {
  fill: none;
  stroke: rgba(255, 255, 255, 0.2);
  stroke-width: 10;
  transition: stroke 0.3s ease;
}

.progress-ring-fill {
  fill: none;
  stroke: rgba(255, 255, 255, 0.7);
  stroke-width: 10;
  stroke-dasharray: 345.6;
  transition: stroke 0.3s ease, stroke-dashoffset 0.1s linear;
}

.timer-progress.timer-danger .progress-ring-bg {
  stroke: rgba(255, 0, 0, 0.2);
}

.timer-progress.timer-danger .progress-ring-fill {
  stroke: rgba(255, 0, 0, 0.9);
}

.timer-progress.timer-danger .time-left {
  color: #ff0000cf;
  text-shadow: 0 0 15px rgba(255, 0, 0, 0.56);
  animation: pulse 0.6s ease-in-out infinite;
}

@keyframes pulse {
  0%, 100% {
    opacity: 1;
  }
  50% {
    opacity: 0.7;
  }
}

.timer-display {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  text-align: center;
  z-index: 5;
}

.time-left {
  color: #ffffff;
  font-size: 1.2em;
  font-weight: 700;
  transition: color 0.3s ease, text-shadow 0.3s ease;
}

.time-total {
  display: none;
}


.info-container{
  display: flex;
  justify-content: space-between;
}

.players-container {
  display: flex;
  flex-direction: row;
  gap: 12px;
  align-items: flex-start;
  justify-content: center;
  flex-wrap: wrap;
  margin-bottom: 16px;
}

</style>
