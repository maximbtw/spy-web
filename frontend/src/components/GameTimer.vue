<template>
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
        <div class="time-left">{{ viewModel.roundTimer.formattedLeft }}</div>
        <div class="time-total">/ {{ viewModel.roundTimer.formattedTotal }}</div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import {useGameViewModel} from "../viewModels/gameViewModel.ts";
import {computed} from "vue";

const viewModel = useGameViewModel();

const progressOffset = computed(() => {
  const totalSeconds = viewModel.roundTimer.totalSeconds ?? 0;
  const timeLeftSeconds = viewModel.roundTimer.timeLeft ?? 0;
  const progress = totalSeconds > 0 ? 1 - (timeLeftSeconds / totalSeconds) : 0;
  const circumference = 2 * Math.PI * 55;

  return progress * circumference;
});

const isDanger = computed(() => {
  return viewModel.roundTimer.timeLeft <= 30;
});
</script>

<style scoped>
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
</style>