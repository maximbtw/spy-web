<template>
  <div class="timer">
    <!-- сколько осталось -->
    Время: {{ viewModel.formattedRoundTimeLeft }} / {{ viewModel.formattedRoundTimeTotal }} <br />
  </div>
</template>

<script setup lang="ts">
import {useGameViewModel} from "../../viewModels/gameViewModel.ts";

const viewModel = useGameViewModel();

</script>

<style scoped>
.timer {
  color: white;
  font-size: 36px;
  line-height: 1.4;
}
</style>
