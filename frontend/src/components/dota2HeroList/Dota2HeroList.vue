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
      <div class="attr-column">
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

      <div class="attr-column">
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

      <div class="attr-column">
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

      <div class="attr-column">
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

.filters {
  display: flex;
  justify-content: left;
  flex-direction: column;
  padding-right: 32px;
  width: 600px;
}
.filters h2 {
  margin: 6px 0 2px;
  font-size: 1.1rem;
  color: #dedede;
  letter-spacing: 0.5px;
  text-shadow: 0 0 5px rgba(255,255,255,0.25);
}


.hero-search-input {
  width: 100%;
  padding: 8px 10px;
  border-radius: 6px;
  border: 1px solid red;
  font-size: 14px;
  margin-bottom: 12px;
  background: #151515;
  color: white;
}

.hero-search-input:focus {
  border-color: red;
  box-shadow: 0 0 10px red;
  outline: none;
}

.heroes-container {
  display: flex;
  flex-direction: column;
  gap: 5px;
}

.attr-column {
  display: flex;
  flex-direction: column;
  padding: 4px;
  gap: 8px;
}

.attr-header {
  font-size: 1.5em;
  font-weight: bold;
  max-width: 120px;
  user-select: none;
}

.attr-str {
  color: var(--strength-color);
}

.attr-agi {
  color: var(--agility-color);
}

.attr-int {
  color: var(--intelligence-color);
}

.attr-uni {
  color: var(--universal-color);
}

.heroes-list {
  display: flex;
  flex-wrap: wrap;
  gap: 2px;
}

.hero-card {
  flex: 0 0 100px;
  height: 110px;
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

