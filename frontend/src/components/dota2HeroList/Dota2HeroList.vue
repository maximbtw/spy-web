<template>
  <div v-if="store.loading" class="loading">
    <p>Loading рукщуы...</p>
  </div>

  <div v-else-if="store.error" class="error">
    <p>{{ store.error }}</p>
  </div>

  <div v-else-if="store.heroes.length === 0" class="empty">
    <p>No heroes found</p>
  </div>
  <div v-else class="list-container">
    <div class="filters">
      <h1>Filters</h1>
      <input
          v-model="store.searchText"
          type="text"
          class="hero-search-input"
          placeholder="Search hero..."
      />

      <h2>Attack</h2>
      <CustomFilterCheckBox v-model="store.rangedFilter" id="RangedFilter" label="Ranged" />
      <CustomFilterCheckBox v-model="store.meleeFilter" id="meleeFilter" label="Melee" />
      <h2>Roles</h2>
      <CustomFilterCheckBox v-model="store.carryFilter" id="carryFilter" label="Carry" />
      <CustomFilterCheckBox v-model="store.supportFilter" id="supportFilter" label="Support" />
      <CustomFilterCheckBox v-model="store.nukerFilter" id="nukerFilter" label="Nuker" />
      <CustomFilterCheckBox v-model="store.disablerFilter" id="disablerFilter" label="Disabler" />
      <CustomFilterCheckBox v-model="store.escapeFilter" id="escapeFilter" label="Escape" />
      <CustomFilterCheckBox v-model="store.durableFilter" id="durableFilter" label="Durable" />
      <CustomFilterCheckBox v-model="store.pusherFilter" id="pusherFilter" label="Pusher" />
      <CustomFilterCheckBox v-model="store.initiatorFilter" id="initiatorFilter" label="Initiator" />
    </div>

    <div class="heroes-container">
      <div class="attr-row">
        <div class="attr-header attr-str">Strength</div>
        <div id="container-Strength" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in store.groupedHeroes['Strength']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              @click="cardClick(hero.id)"
              @right-click="cardRightClick"
          />
        </div>
      </div>

      <div class="attr-row">
        <div class="attr-header attr-agi">Agility</div>
        <div id="container-Agility" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in store.groupedHeroes['Agility']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              @click="cardClick(hero.id)"
              @right-click="cardRightClick"
          />
        </div>
      </div>

      <div class="attr-row">
        <div class="attr-header attr-int">Intelligence</div>
        <div id="container-Intelligence" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in store.groupedHeroes['Intelligence']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              @click="cardClick(hero.id)"
              @right-click="cardRightClick"
          />
        </div>
      </div>

      <div class="attr-row">
        <div class="attr-header attr-uni">Universal</div>
        <div id="container-Universal" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in store.groupedHeroes['Universal']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              @click="cardClick(hero.id)"
              @right-click="cardRightClick"
          />
        </div>
      </div>
    </div>

  </div>

</template>

<script setup lang="ts">
import {onMounted} from 'vue'
import {useDota2HeroListStore} from "./dota2HeroListStore.ts";
import Dota2HeroListCard from "./Dota2HeroListCard.vue";
import {useDataPuckStore} from "../../stores/dataPuckStore.ts";
import CustomFilterCheckBox from "../CustomFilterCheckBox.vue";

const store = useDota2HeroListStore()
const dataPuckStore = useDataPuckStore()

interface Props {
  spyMode: boolean
}

const props = withDefaults(defineProps<Props>(), {spyMode: false})

onMounted(async () => {
  await dataPuckStore.loadDota2Heroes()
})


function cardClick(id: number) {
  if (props.spyMode) {
    store.toggleEliminated(id);
  }
}

function cardRightClick(id: number) {
  if (props.spyMode) {
    store.toggleSpySuspicion(id);
  }
}

</script>

<style scoped>
.list-container {
  display: flex;
  padding: 12px 6px;
  margin: 0 auto;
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



.heroes-container {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.attr-row {
  display: flex;
  align-items: flex-start;
}

.attr-header {
  padding: 6px;
  font-size: 1.3em;
  font-weight: 700;
  min-width: 40px;
  user-select: none;
  flex-shrink: 0;
  writing-mode: vertical-rl;
  text-orientation: mixed;
  transform: rotate(180deg);
  display: flex;
  align-items: center;
  justify-content: center;
  letter-spacing: 1px;
  text-shadow: 0 0 8px rgba(0, 0, 0, 0.5);
}

.attr-str {
  color: var(--strength-color);
  text-shadow: 0 0 10px rgba(255, 100, 100, 0.3);
}

.attr-agi {
  color: var(--agility-color);
  text-shadow: 0 0 10px rgba(100, 200, 100, 0.3);
}

.attr-int {
  color: var(--intelligence-color);
  text-shadow: 0 0 10px rgba(100, 150, 255, 0.3);
}

.attr-uni {
  color: var(--universal-color);
  text-shadow: 0 0 10px rgba(200, 200, 100, 0.3);
}

.heroes-list {
  display: flex;
  flex-wrap: wrap;
  gap: 2px;
}

.hero-card {
  flex: 0 0 94px;
  border-radius: 4px;
  overflow: hidden;
  cursor: pointer;
  display: flex;
  flex-direction: column;
}

.hero-card:hover {
  transform: translateY(-3px);
}

</style>

