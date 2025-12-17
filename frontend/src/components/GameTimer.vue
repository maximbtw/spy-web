<template>
  <div class="timer-container">
    <div
        class="timer-progress"
        :class="{
        'timer-phase-on-surface': colorPhase === 'on-surface',
        'timer-phase-warning': colorPhase === 'warning',
        'timer-phase-error': colorPhase === 'error'
      }"
    >
      <svg class="progress-ring" viewBox="0 0 120 120">
        <circle
            class="progress-ring-bg"
            cx="60"
            cy="60"
            r="55"
        />
        <circle
            class="progress-ring-fill"
            cx="60"
            cy="60"
            r="55"
            :style="{ strokeDashoffset: progressOffset }"
        />
      </svg>

      <div class="timer-display">
        <div class="time-left">
          {{ formattedLeft }}
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'

const props = defineProps<{
  leftSeconds: number
  totalSeconds: number
}>()

const RADIUS = 55
const CIRCUMFERENCE = 2 * Math.PI * RADIUS

const formattedLeft = computed(() => formatTime(props.leftSeconds))

const progressOffset = computed(() => {
  const total = props.totalSeconds
  const left = props.leftSeconds

  if (total <= 0) return 0

  const fraction = Math.max(0, Math.min(1, left / total))
  return CIRCUMFERENCE * (1 - fraction)
})

const colorPhase = computed(() => {
  const total = props.totalSeconds
  if (total <= 0) return 'on-surface'

  const ratio = props.leftSeconds / total

  if (ratio > 0.3) return 'on-surface'
  if (ratio > 0.2) return 'warning'
  return 'error'
})

function formatTime(sec: number) {
  const total = Math.floor(sec)
  const minutes = Math.floor(total / 60)
  const seconds = total % 60 + 1
  return `${minutes}:${seconds.toString().padStart(2, '0')}`
}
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
}

.progress-ring-bg {
  fill: none;
  stroke: rgba(var(--v-theme-on-surface), 0.15);
  stroke-width: 10;
}

.progress-ring-fill {
  fill: none;
  stroke: rgba(var(--v-theme-on-surface), 0.85);
  stroke-width: 10;
  stroke-dasharray: 345.6;
  stroke-dashoffset: 0;
  stroke-linecap: round;
  transition: stroke 0.3s ease, stroke-dashoffset 0.1s linear;
}

/* =======================
   PHASE COLORS
   ======================= */
.timer-phase-warning .progress-ring-fill {
  stroke: rgba(var(--v-theme-warning), 0.95);
}

.timer-phase-error .progress-ring-fill {
  stroke: rgb(var(--v-theme-error));
  animation: timer-blink 0.8s ease-in-out infinite;
}

.timer-phase-error .progress-ring {
  filter: drop-shadow(0 0 12px rgba(var(--v-theme-error), 0.7));
}

/* =======================
   TEXT
   ======================= */
.timer-display {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  text-align: center;
  z-index: 2;
}

.time-left {
  font-size: 1.2em;
  font-weight: 700;
}

.timer-phase-error .time-left {
  color: rgb(var(--v-theme-error));
  text-shadow: 0 0 12px rgba(var(--v-theme-error), 0.7);
  animation: timer-blink 0.8s ease-in-out infinite;
}

/* =======================
   ANIMATION
   ======================= */
@keyframes timer-blink {
  0%, 100% { opacity: 1; }
  50% { opacity: 0.5; }
}
</style>
