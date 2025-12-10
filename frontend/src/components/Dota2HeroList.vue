<template>
  <div class="characters-container">
    <button @click="toggleSpy" style="margin-bottom: 16px; padding: 8px 16px; background: #cf2e06; color: white; border: none; border-radius: 4px; cursor: pointer; align-self: center;">
      Toggle Spy ({{ gameStore?.playerIsSpy?.value ? 'Spy' : 'Normal' }})
    </button>
    <div v-if="!store || store.loading" class="loading">
      <p>Loading characters...</p>
    </div>

    <div v-else-if="store.error" class="error">
      <p>{{ store.error }}</p>
    </div>

    <div v-else-if="!store.heroes || store.heroes.length === 0" class="empty">
      <p>No heroes found</p>
    </div>

    <div v-else class="heroes-container">
      <div class="attr-column">
        <div class="attr-header attr-str" :class="{ 'spy-mode': isSpy }" @click="eliminateAllInAttribute('Strength')">Strength</div>
        <div id="container-Strength" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in store.gropedHeroes['Strength']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              :player-is-spy="isSpy"
              @click="cardClick(hero.id)"
              @right-click="cardRightClick"
          />
        </div>
      </div>
      <div class="attr-column">
        <div class="attr-header attr-agi" :class="{ 'spy-mode': isSpy }" @click="eliminateAllInAttribute('Agility')">Agility</div>
        <div id="container-Agility" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in store.gropedHeroes['Agility']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              :player-is-spy="isSpy"
              @click="cardClick(hero.id)"
              @right-click="cardRightClick"
          />
        </div>
      </div>
      <div class="attr-column">
        <div class="attr-header attr-int" :class="{ 'spy-mode': isSpy }" @click="eliminateAllInAttribute('Intelligence')">Intelligence</div>
        <div id="container-Intelligence" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in store.gropedHeroes['Intelligence']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              :player-is-spy="isSpy"
              @click="cardClick(hero.id)"
              @right-click="cardRightClick"
          />
        </div>
      </div>
      <div class="attr-column">
        <div class="attr-header attr-uni" :class="{ 'spy-mode': isSpy }" @click="eliminateAllInAttribute('Universal')">Universal</div>
        <div id="container-Universal" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in store.gropedHeroes['Universal']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              :player-is-spy="isSpy"
              @click="cardClick(hero.id)"
              @right-click="cardRightClick"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import {onMounted, ref} from 'vue'
import {useDota2HeroesStore} from "../stores/dota2HeroesStore.ts";
import Dota2HeroListCard from "./Dota2HeroListCard.vue";

const store = useDota2HeroesStore()
const isSpy = ref(true)

onMounted(async () => {
  if (!store.heroes || store.heroes.length === 0) {
    console.log('Loading heroes...')
    await store.load()
    console.log('Heroes loaded:', store.heroes.length)
  }
})

function cardClick(id: number) {
  if (isSpy.value) {
    store.cardEliminated(id, isSpy.value);
  }
}

function cardRightClick(id: number) {
  if (isSpy.value) {
    store.toggleSpySuspicion(id);
  }
}

function toggleSpy(): void {
  isSpy.value = !isSpy.value
}

function eliminateAllInAttribute(attribute: string) {
  // Только шпионы могут отключать карточки
  if (!isSpy.value) return;
  
  const heroes = store.gropedHeroes[attribute];
  if (heroes) {
    // Для шпиона: проверяем активных героев без учета current
    const hasActiveHeroes = heroes.some(hero => !hero.eliminated && !hero.spySuspicion);
    
    heroes.forEach(hero => {
      // Сбрасываем все статусы
      hero.spySuspicion = false;
      
      // Если есть активные герои - отключаем всех, иначе включаем всех
      if (hasActiveHeroes && !hero.eliminated) {
        hero.eliminated = true;
      } else if (!hasActiveHeroes && hero.eliminated) {
        hero.eliminated = false;
      }
    });
  }
}

</script>

<style scoped>
.characters-container {
  padding: 12px 6px;
  margin: 0 auto;
  display: flex;
  flex-direction: column;
  align-items: center;
  background: #1f1f1f;
  width: 100%;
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
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 0;
  grid-auto-flow: dense;
}

.attr-header{
  font-size: 1.2em;
  font-weight: 700;
  padding: 6px 10px;
  margin: 0 0 6px 0;
  color: var(--dota-title-color);
  text-shadow: 0 0 15px var(--dota-title-shadow), 0 2px 4px rgba(0, 0, 0, 0.6);
  background: linear-gradient(180deg, rgba(199, 160, 83, 0.1) 0%, rgba(199, 160, 83, 0.05) 100%);
  text-align: center;
}

.attr-header.spy-mode {
  cursor: pointer;
}

.attr-str{
  color: #ff4444;
}

.attr-agi{
  color: #44ff44;
}

.attr-int{
  color: #4488ff;
}

.attr-uni{
  color: #ffffff;
  text-shadow: 0 0 20px rgba(255, 255, 255, 0.4), 0 2px 4px rgba(0, 0, 0, 0.6);
}

.hero-card {
  border-radius: 4px;
  overflow: hidden;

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
  gap: 0;
  margin: 0 auto;
  max-width: 100%;
}

@media (max-width: 1600px) { .heroes-container { grid-template-columns: repeat(4, 1fr); } }
@media (max-width: 1200px) { .heroes-container { grid-template-columns: repeat(3, 1fr); } }
@media (max-width: 900px) { .heroes-container { grid-template-columns: repeat(2, 1fr); } }
@media (max-width: 600px) { .heroes-container { grid-template-columns: 1fr; } }

.attr-column {
  display: flex;
  flex-direction: column;
  padding: 4px;
}

</style>

