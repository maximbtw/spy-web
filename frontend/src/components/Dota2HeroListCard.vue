<template>
  <div class="hero-card" :class="getCardClasses()" @contextmenu.prevent="handleRightClick">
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
import {computed} from "vue";
import {useGameStore} from "../stores/gameStore.ts";

interface Props {
  item: Dota2Hero
  playerIsSpy?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  playerIsSpy: false
})

const gameStore = useGameStore()

const emit = defineEmits<{
  rightClick: [id: number]
}>()

function handleImageError(event: Event): void {
  const img = event.target as HTMLImageElement
  img.src = 'https://via.placeholder.com/256?text=No+Image'
}

function handleRightClick(): void {
  if (props.playerIsSpy) {
    emit('rightClick', props.item.id)
  }
}

function getCardClasses() {
  const isSpy = props.playerIsSpy
  const classes: Record<string, boolean> = {
    spy: isSpy
  }
  
  if (isSpy) {
    // Для шпиона: только eliminated или spySuspicion
    if (props.item.eliminated) {
      classes.eliminated = true
    } else if (props.item.spySuspicion) {
      classes.spySuspicion = true
    }
  } else {
    // Для обычного игрока: current > eliminated
    if (props.item.current) {
      classes.current = true
    } else if (props.item.eliminated) {
      classes.eliminated = true
    }
  }
  
  return classes
}

</script>

<style scoped>
.hero-card {
  background: linear-gradient(145deg, var(--dota-card-gradient-start) 0%, var(--dota-card-gradient-end) 100%);
  border: 2px solid #8a8a8a00;
  border-radius: 16px;
  overflow: hidden;
  box-shadow: 0 20px 60px var(--dota-card-shadow), 0 0 40px var(--dota-card-shadow-inner);
  margin: 2px;
  min-height: 140px;
}

.hero-card.spy {
  cursor: pointer;
}

.hero-card:not(.spy):hover {
  transform: translateY(-2px);
  border-color: var(--dota-discord-hover-border);
  box-shadow: 0 6px 20px var(--dota-discord-hover-shadow), inset 0 1px 0 rgba(255, 255, 255, 0.12);
}

.eliminated {
  opacity: 0.25;
  filter: grayscale(100%) blur(0.5px) brightness(120%);
  transform: none !important;
  box-shadow: none !important;
  border-color: rgba(255, 255, 255, 0.1) !important;
}

.current {
  border-color: #00ff00 !important;
  box-shadow: 0 0 20px rgba(0, 255, 0, 0.6), 0 0 40px rgba(0, 255, 0, 0.3) !important;
  filter: brightness(1.2) saturate(1.3);
  transform: scale(1.02);
}

.current:hover {
  transform: scale(1.02) !important;
  border-color: #00ff00 !important;
  box-shadow: 0 0 20px rgba(0, 255, 0, 0.6), 0 0 40px rgba(0, 255, 0, 0.3) !important;
}

/* Стили для шпиона */
.spy.current {
  border-color: #ff0000 !important;
  box-shadow: 0 0 20px rgba(255, 0, 0, 0.6), 0 0 40px rgba(255, 0, 0, 0.3) !important;
  filter: brightness(1.2) saturate(1.3);
  transform: scale(1.02);
}

.spy.current:hover {
  transform: scale(1.02) !important;
  border-color: #ff0000 !important;
  box-shadow: 0 0 20px rgba(255, 0, 0, 0.6), 0 0 40px rgba(255, 0, 0, 0.3) !important;
}

/* Эффект наведения для шпиона */
.hero-card.spy:hover {
  transform: translateY(-2px);
  border-color: #ff0000 !important;
  box-shadow: 0 6px 20px rgba(255, 0, 0, 0.6), inset 0 1px 0 rgba(255, 255, 255, 0.12) !important;
}

/* Стиль подозрения для шпиона */
.spySuspicion {
  border-color: #ffe !important;
  box-shadow: 0 0 10px rgba(255, 255, 231, 0.22), 0 0 10px rgba(255, 255, 232, 0.12) !important;
  filter: brightness(1.1);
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
  color: var(--dota-title-color);
  font-weight: 700;
  text-shadow: 0 0 15px var(--dota-title-shadow), 0 2px 4px rgba(0, 0, 0, 0.6);
}

.hero-attack {
  text-align: left;
  margin: 0 0 2px 0;
  font-size: 0.7em;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  color: var(--dota-subtitle-color);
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
  color: var(--dota-info-text-color);
}

</style>