<template>
  <div class="hero-card" :class="{ eliminated: item.eliminated }">
    <div class="hero-image">
      <img
          :src="item.imageUrl"
          :alt="item.localized_name"
          @error="handleImageError"
      />
    </div>
    <div class="hero-info">
      <h3 class="hero-name">{{ item.localized_name }}</h3>
      <p class="hero-attack">{{ item.attack_type }}</p>
      <div class="character-roles">
        <span>{{item.roles.join(', ') }}</span>
      </div>
    </div>
  </div>
</template>


<script setup lang="ts">
import {Dota2Hero} from "../types/api.ts";

defineProps<{
  item: Dota2Hero;
}>();

function handleImageError(event: Event): void {
  const img = event.target as HTMLImageElement
  img.src = 'https://via.placeholder.com/256?text=No+Image'
}

</script>

<style scoped>
.hero-card {
  background: var(--secondary-background-color);
  border-radius: 10px;
  overflow: hidden;
  border: 1px solid rgba(255, 255, 255, 0.05);
  box-shadow: 0 0 6px rgba(0, 0, 0, 0.4);

  transition:
      transform 0.25s ease,
      box-shadow 0.25s ease,
      border-color 0.25s ease;
  cursor: pointer;
}

.hero-card:hover {
  transform: translateY(-4px);
  border-color: var(--primary-color);
  box-shadow:
      0 0 10px rgba(207, 46, 6, 0.4),
      0 4px 18px rgba(0, 0, 0, 0.5);
}

.eliminated {
  opacity: 0.45;
  filter: grayscale(100%);
  transform: none !important;
  box-shadow: none !important;
  border-color: rgba(255, 255, 255, 0.1) !important;
}

.hero-image {
  width: 100%;
  object-fit: cover;
}

.hero-image img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.hero-info {
  padding: 8px 8px 16px;
}

.hero-name {
  text-align: left;
  margin: 0 0 5px 0;
  font-size: 0.7em;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  color: var(--text-color);
  font-weight: bold;
}

.hero-attack {
  text-align: left;
  margin: 0 0 5px 0;
  font-size: 0.7em;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  color: var(--text-color);
}

.character-roles {
  text-align: left;
  font-size: 0.5em;
  margin-top: 4px;
  font-style: italic;
  overflow: hidden;
  text-overflow: ellipsis;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  line-clamp: 2;
  -webkit-box-orient: vertical;
  color: var(--text-color);
}

</style>