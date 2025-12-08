<template>
  <div class="characters-container">
    <div v-if="store.loading" class="loading">
      <p>Loading characters...</p>
    </div>

    <div v-else-if="store.error" class="error">
      <p>{{ store.error }}</p>
    </div>

    <div v-else-if="store.heroes.length === 0" class="empty">
      <p>No heroes found</p>
    </div>

    <div v-else class="heroes-container">
      <div class="attr-column">
        <div class="attr-header attr-str">Strength</div>
        <div id="container-Strength" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in store.gropedHeroes['Strength']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              @click="cardClick(hero.id)"
          />
        </div>
      </div>
      <div class="attr-column">
        <div class="attr-header attr-agi">Agility</div>
        <div id="container-Agility" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in store.gropedHeroes['Agility']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              @click="cardClick(hero.id)"
          />
        </div>
      </div>
      <div class="attr-column">
        <div class="attr-header attr-int">Intelligence</div>
        <div id="container-Intelligence" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in store.gropedHeroes['Intelligence']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              @click="cardClick(hero.id)"
          />
        </div>
      </div>
      <div class="attr-column">
        <div class="attr-header attr-uni">Universal</div>
        <div id="container-Universal" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in store.gropedHeroes['Universal']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              @click="cardClick(hero.id)"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import {onMounted} from 'vue'
import {useDota2HeroesStore} from "../stores/dota2HeroesStore.ts";
import Dota2HeroListCard from "./Dota2HeroListCard.vue";

const store = useDota2HeroesStore()

onMounted(async () => {
  if (store.heroes.length === 0) {
    await store.load()
  }
})

function cardClick(id: number) {
  store.cardEliminated(id);
}

</script>

<style scoped>
.characters-container {
  padding: 24px;
  margin: 0 auto;
}

.loading,
.error,
.empty {
  text-align: center;
  padding: 48px;
  color: #666;
}

.error {
  color: #dc2626;
}

.heroes-list {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  justify-content: center;
}

.attr-header{
  font-size: 24px;
  font-weight: bold;
  padding-bottom: 16px;
}

.attr-str{
  color: var(--strength-color);
}

.attr-agi{
  color: var(--agility-color);
}

.attr-int{
  color: var(--intelligence-color);
}

.attr-uni{
  color: var(--universal-color);
}

.hero-card {
  border-radius: 6px;
  width: 140px;
  height: 180px;
  overflow: hidden;
  transition: all 0.2s ease;
  cursor: pointer;
  position: relative;
  display: flex;
  flex-direction: column;
}

.hero-card:hover {
  transform: translateY(-3px);
}

.heroes-container {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 10px;
}

@media (max-width: 1200px) { .heroes-container { grid-template-columns: repeat(2, 1fr); } }
@media (max-width: 768px) { .heroes-container { grid-template-columns: 1fr; } }

.attr-column {
  background: black;
  padding: 10px;
  border-radius: 8px;
}

.heroes-list {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  justify-content: center;
}

</style>

