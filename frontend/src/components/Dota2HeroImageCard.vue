<template>
  <div class="hero-image-card">
    <img
        :src="item.imageUrl"
        :alt="item.localized_name"
        @error="handleImageError"
    />
  </div>
</template>

<script setup lang="ts">
import {Dota2Hero} from "../types/api.ts";

interface Props {
  item: Dota2Hero
}

defineProps<Props>()

function handleImageError(event: Event): void {
  const img = event.target as HTMLImageElement
  img.src = 'https://via.placeholder.com/256?text=No+Image'
}
</script>

<style scoped>
.hero-image-card {
  background: linear-gradient(145deg, var(--dota-card-gradient-start) 0%, var(--dota-card-gradient-end) 100%);
  border: 2px solid #8a8a8a00;
  border-radius: 16px;
  overflow: hidden;
  box-shadow: 0 20px 60px var(--dota-card-shadow), 0 0 40px var(--dota-card-shadow-inner);
  width: 100%;
  height: 100%;
}

img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
}
</style>
