<template>
  <div> {{game.shortCode}} </div>
</template>

<script setup lang="ts">
import {useGameStore} from "../../stores/gameStore.ts";
import {computed} from "vue";

const gameStore = useGameStore()

const game = computed(() => gameStore.gameRoom!)
</script>

<style scoped>

</style>