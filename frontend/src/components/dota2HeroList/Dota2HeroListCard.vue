<template>
  <div
      class="hero-card"
      :class="{
      eliminated: item.eliminated,
      spySuspicion: item.spySuspicion,
    }"
      @contextmenu.prevent="handleRightClick"
  >
    <div class="hero-image">
      <img
          :src="item.imageUrl"
          :alt="item.localized_name"
          @error="handleImageError"
      />
    </div>
    <div class="hero-info">
      <h3 class="hero-name">
        <a :href="item.url" target="_blank" class="hero-link">
          {{ item.localized_name }}
        </a>
      </h3>
      <p class="hero-attack">{{ item.attack_type }}</p>
      <div class="character-roles">
        <span>{{ item.roles.join(', ') }}</span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import {dota2HeroListItem} from "./dota2HeroListItem.ts";

interface Props {
  item: dota2HeroListItem
}

const props = withDefaults(defineProps<Props>(), {})

const emit = defineEmits<{
  rightClick: [id: number]
}>()

function handleImageError(event: Event): void {
  const img = event.target as HTMLImageElement
  img.src = 'https://via.placeholder.com/256?text=No+Image'
}

function handleRightClick(): void {
  emit('rightClick', props.item.id)
}
</script>

<style scoped>
.hero-card {
  background: linear-gradient(145deg, var(--modal-gradient-start) 0%, var(--modal-gradient-end) 100%);
  border: 2px solid #8a8a8a00;
  border-radius: 16px;
  overflow: hidden;
  user-select: none;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.6), 0 4px 12px rgba(0, 0, 0, 0.4);
  transition: all 0.3s ease;
}

.hero-card:hover {
  transform: translateY(-4px);
  border-color: var(--dota-discord-hover-border);
  box-shadow: 0 12px 32px rgba(0, 0, 0, 0.8), 0 6px 16px rgba(0, 0, 0, 0.5), inset 0 1px 0 rgba(255, 255, 255, 0.12);
}

.eliminated {
  opacity: 0.25;
  filter: grayscale(100%) blur(0.5px) brightness(120%);
  transform: none !important;
  box-shadow: none !important;
  border-color: rgba(255, 255, 255, 0.1) !important;
}

.spySuspicion {
  border-color: #ff2a2a !important;
  box-shadow:
      0 0 10px rgba(255, 42, 42, 0.7),
      0 0 20px rgba(255, 42, 42, 0.5),
      0 0 30px rgba(255, 42, 42, 0.35) !important;
  filter: brightness(1.15);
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
  padding: 6px;
}

.hero-name {
  text-align: left;
  margin: 0 0 2px 0;
  font-size: 1em;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  color: var(--title-color);
  font-weight: 700;
  text-shadow: 0 0 15px var(--title-shadow), 0 2px 4px rgba(0, 0, 0, 0.6);
}

.hero-link {
  color: inherit;
  text-decoration: none;
  cursor: pointer;
}

.hero-link:hover {
  text-decoration: underline;
}

.hero-attack {
  text-align: left;
  margin: 0 0 2px 0;
  font-size: 0.7em;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  color: var(--subtitle-color);
}

.character-roles {
  text-align: left;
  font-size: 0.5em;
  font-style: italic;
  overflow: hidden;
  text-overflow: ellipsis;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  line-clamp: 2;
  -webkit-box-orient: vertical;
  color: var(--info-text-color);
}

</style>