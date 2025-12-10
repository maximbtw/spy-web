<template>
  <div class="timer">
    <!-- сколько осталось -->
    Время: {{ formattedLeft }} / {{ formattedTotal }} <br />
  </div>
</template>

<script setup lang="ts">
import { useGameStore } from "../../stores/gameStore.ts";
import { computed, ref, onMounted, onUnmounted } from "vue";

const gameStore = useGameStore()
const game = computed(() => gameStore.gameRoom!)

const timePassed = ref(0)
const timeLeft = ref(0)

function updateTimer() {
  const start = new Date(game.value.roundStartedAt!).getTime()
  const now = Date.now()

  const passed = (now - start) / 1000
  timePassed.value = passed

  const duration = game.value.settings.roundDurationInSeconds
  timeLeft.value = Math.max(duration - passed, 0)
}

function format(sec: number) {
  const total = Math.floor(sec)
  const minutes = Math.floor(total / 60)
  const seconds = total % 60
  return `${minutes}:${seconds.toString().padStart(2, "0")}`
}

const formattedLeft = computed(() => format(timeLeft.value))
const formattedTotal = computed(() => format(game.value.settings.roundDurationInSeconds))

let interval: number

onMounted(() => {
  updateTimer()
  interval = window.setInterval(updateTimer, 1000)
})

onUnmounted(() => clearInterval(interval))
</script>

<style scoped>
.timer {
  color: white;
  font-size: 36px;
  line-height: 1.4;
}
</style>
