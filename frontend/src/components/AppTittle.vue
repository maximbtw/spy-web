<template>
  <h1 class="title" @click="$emit('click')">
    SPY
    <img :src="spyLogo" alt="spy logo" class="spy-logo">
    GAME
  </h1>
</template>

<script setup lang="ts">
import spyLogo from "../assets/spy-logo.png";

</script>

<style scoped>
.title {
  margin: 0;
  text-align: center;
  font-size: 2.5em;
  letter-spacing: 2px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.spy-logo {
  height: 1em;
  width: auto;
  display: inline-block;
  filter: brightness(60%) saturate(100%) invert(100%) sepia(50%) saturate(100%) hue-rotate(330deg);
  user-select: none;
  -webkit-user-select: none;
  -moz-user-select: none;
  -ms-user-select: none;
  pointer-events: none;
}
</style>