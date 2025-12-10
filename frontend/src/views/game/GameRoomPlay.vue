<template>
  <div class="game-container" :class="{ 'no-padding': viewModel.isInProgress }">
    <div class="top-bar">
      <div class="current-hero-container">
        <Dota2HeroImageCard v-if="currentHero" :item="currentHero" />
      </div>
      <div class="timer-container">
        <div class="timer">
          Время: {{ viewModel.formattedRoundTimeLeft }} / {{ viewModel.formattedRoundTimeTotal }}
        </div>
      </div>
      <div class="current-hero-container">
        <Dota2HeroImageCard v-if="currentHero" :item="currentHero" />
      </div>
    </div>
    <Dota2HeroList />
  </div>
</template>

<script setup lang="ts">
import {useGameViewModel} from "../../viewModels/gameViewModel.ts";
import {useDota2HeroesStore} from "../../stores/dota2HeroesStore.ts";
import Dota2HeroList from "../../components/Dota2HeroList.vue";
import Dota2HeroImageCard from "../../components/Dota2HeroImageCard.vue";
import {computed} from "vue";

const viewModel = useGameViewModel();
const heroStore = useDota2HeroesStore();

const currentHero = computed(() => {
  return heroStore.heroes?.find(hero => hero.current);
});

</script>

<style scoped>
.game-container {
  display: flex;
  flex-direction: column;
  gap: 20px;
  padding: 20px;
  width: 100%;
  min-height: 100vh;
  background: #1f1f1f;
}

.game-container.no-padding {
  padding: 0;
  gap: 0;
}

.top-bar {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 20px;
  padding: 20px;
}

.current-hero-container {
  width: 180px;
  flex-shrink: 0;
}

.timer-container {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: center;
}

.timer {
  color: white;
  font-size: 1.5em;
  line-height: 1.4;
  text-align: center;
}
</style>
