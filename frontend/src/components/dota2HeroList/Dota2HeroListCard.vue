<template>
  <div
      class="hero-card"
      :class="{
      eliminated: viewModel.getHeroState(item.id) === GameDataPuckItemState.Eliminated && spyMode,
      suspicion: viewModel.getHeroState(item.id) === GameDataPuckItemState.Suspicious && spyMode,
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
    <Transition name="fade">
      <v-btn
          v-if="spyMode"
          @click.stop="handleSelectClick"
          class="target-overlay-btn"
          color="secondary"
          variant="flat"
      >
        select
      </v-btn>
    </Transition>
  </div>
</template>

<script setup lang="ts">
import {GameDataPuckItemState} from "../../types/game/gameDataPuckItemState.ts";
import {useDota2HeroLisViewModel} from "./dota2HeroListViewModel.ts";
import {Dota2Hero} from "../../types/api.ts";

interface Props {
  item: Dota2Hero,
  spyMode: boolean
}

const props = withDefaults(defineProps<Props>(), {spyMode: false})

const viewModel = useDota2HeroLisViewModel();

const emit = defineEmits<{
  rightClick: [id: number],
  select: [id: number]
}>()

function handleImageError(event: Event): void {
  const img = event.target as HTMLImageElement
  img.src = 'https://via.placeholder.com/256?text=No+Image'
}

function handleRightClick(): void {
  emit('rightClick', props.item.id)
}

function handleSelectClick(): void {
  emit('select', props.item.id)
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
  position: relative;
}

.hero-card:hover {
  transform: translateY(-4px);
}

.eliminated {
  opacity: 0.25;
  filter: grayscale(100%) blur(0.5px) brightness(120%);
  transform: none !important;
  box-shadow: none !important;
  border-color: rgba(255, 255, 255, 0.1) !important;
}

.suspicion {
  border: 2px solid var(--primary-color) !important;
  animation: box-glow 1.2s ease-in-out infinite alternate !important;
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

.target-overlay-btn {
  position: absolute;
  bottom: 0;
  left: 0;
  width: 100%;
  height: 30px !important;
  z-index: 10;

  transform: translateY(100%);
  transition: transform 0.3s ease-out;
}

.hero-card:hover .target-overlay-btn {
  transform: translateY(0);
}

</style>