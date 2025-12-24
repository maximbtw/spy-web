<template>
  <div v-if="viewModel.heroes.length === 0" class="empty">
    <p>{{ $t('heroes.empty') }}</p>
  </div>
  <div v-else class="list-container">
    <div class="filters">
      <div class="filters-group">
        <label id="heroSearchLabel">{{ $t('heroes.searchLabel') }}</label>
        <v-text-field
            v-model="viewModel.searchText"
            class="hero-search-input"
            :placeholder="$t('heroes.searchPlaceholder')"
            variant="solo-filled"
            density="compact"
            :aria-labelledby="'heroSearchLabel'"
            hide-details/>
      </div>
      <div class="filters-group">
        <h2 class="filter-subtitle">{{ $t('heroes.filters.attack') }}</h2>
        <v-checkbox
            v-model="viewModel.rangedFilter"
            :label="$t('heroes.filters.ranged')"
            density="compact"
            hide-details
            color="primary"
            class="filter-checkbox"
        />
        <v-checkbox
            v-model="viewModel.meleeFilter"
            :label="$t('heroes.filters.melee')"
            density="compact"
            hide-details
            color="primary"
            class="filter-checkbox"
        />
      </div>
      <div class="filters-group">
        <h2 class="filter-subtitle">{{ $t('heroes.filters.roles') }}</h2>
        <v-checkbox
            v-model="viewModel.carryFilter"
            :label="$t('heroes.filters.carry')"
            density="compact"
            hide-details
            color="primary"
            class="filter-checkbox"
        />
        <v-checkbox
            v-model="viewModel.supportFilter"
            :label="$t('heroes.filters.support')"
            density="compact"
            hide-details
            color="primary"
            class="filter-checkbox"
        />
        <v-checkbox
            v-model="viewModel.nukerFilter"
            :label="$t('heroes.filters.nuker')"
            density="compact"
            hide-details
            color="primary"
            class="filter-checkbox"
        />
        <v-checkbox
            v-model="viewModel.disablerFilter"
            :label="$t('heroes.filters.disabler')"
            density="compact"
            hide-details
            color="primary"
            class="filter-checkbox"
        />
        <v-checkbox
            v-model="viewModel.escapeFilter"
            :label="$t('heroes.filters.escape')"
            density="compact"
            hide-details
            color="primary"
            class="filter-checkbox"
        />
        <v-checkbox
            v-model="viewModel.durableFilter"
            :label="$t('heroes.filters.durable')"
            density="compact"
            hide-details
            color="primary"
            class="filter-checkbox"
        />
        <v-checkbox
            v-model="viewModel.pusherFilter"
            :label="$t('heroes.filters.pusher')"
            density="compact"
            hide-details
            color="primary"
            class="filter-checkbox"
        />
        <v-checkbox
            v-model="viewModel.initiatorFilter"
            :label="$t('heroes.filters.initiator')"
            density="compact"
            color="primary"
            hide-details
            class="filter-checkbox"
        />
        <v-divider
            color="high-emphasis"
            variant="solid"
            thickness="2"
        />
      </div>
      <div v-if="props.spyMode" class="filters-group">
        <v-checkbox
            v-model="viewModel.showEliminated"
            :label="$t('heroes.filters.showEliminated')"
            density="compact"
            color="primary"
            hide-details
            class="filter-checkbox"
        />
        <v-divider
            color="high-emphasis"
            variant="solid"
            thickness="2"
        />
      </div>
      <v-btn
          @click="viewModel.reset()"
          variant="tonal"
      >{{ $t('heroes.filters.reset') }}</v-btn>
    </div>

    <div class="heroes-container">
      <div class="attr-row">
        <div class="attr-header attr-str">{{ $t('heroes.attr.str') }}</div>
        <div id="container-Strength" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in viewModel.groupedHeroes['Strength']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              @click="cardClick(hero.id)"
              @right-click="cardRightClick"
              @select="cardSelect"
              :spy-mode="spyMode"
          />
        </div>
      </div>

      <div class="attr-row">
        <div class="attr-header attr-agi">{{ $t('heroes.attr.agi') }}</div>
        <div id="container-Agility" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in viewModel.groupedHeroes['Agility']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              @click="cardClick(hero.id)"
              @right-click="cardRightClick"
              @select="cardSelect"
              :spy-mode="spyMode"
          />
        </div>
      </div>

      <div class="attr-row">
        <div class="attr-header attr-int">{{ $t('heroes.attr.int') }}</div>
        <div id="container-Intelligence" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in viewModel.groupedHeroes['Intelligence']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              @click="cardClick(hero.id)"
              @right-click="cardRightClick"
              @select="cardSelect"
              :spy-mode="spyMode"
          />
        </div>
      </div>

      <div class="attr-row">
        <div class="attr-header attr-uni">{{ $t('heroes.attr.uni') }}</div>
        <div id="container-Universal" class="heroes-list">
          <Dota2HeroListCard
              v-for="hero in viewModel.groupedHeroes['Universal']"
              class="hero-card"
              :key="hero.id"
              :item="hero"
              @click="cardClick(hero.id)"
              @right-click="cardRightClick"
              @select="cardSelect"
              :spy-mode="spyMode"
          />
        </div>
      </div>
    </div>

  </div>

</template>

<script setup lang="ts">
import {onMounted} from 'vue'
import {useDota2HeroLisViewModel} from "../../viewModels/dota2HeroListViewModel.ts";
import Dota2HeroListCard from "./Dota2HeroListCard.vue";
import {useDataPuckStore} from "../../stores/dataPuckStore.ts";

const viewModel = useDota2HeroLisViewModel()
const dataPuckStore = useDataPuckStore()

interface Props {
  spyMode: boolean
}

const props = withDefaults(defineProps<Props>(), {spyMode: false})

const emit = defineEmits<{
  selectCard: [id: number]
}>()

onMounted(async () => {
  await dataPuckStore.loadDota2Heroes()
})

function cardClick(id: number) {
  if (props.spyMode) {
    viewModel.toggleEliminated(id);
  }
}

function cardRightClick(id: number) {
  if (props.spyMode) {
    viewModel.toggleSpySuspicion(id);
  }
}

function cardSelect(id: number) {
  if (props.spyMode) {
    emit('selectCard', id)
  }
}

</script>

<style scoped>
.list-container {
  display: grid;
  grid-template-columns: 200px 1fr;
  gap: 20px;
  margin: 0 auto;
  width: 100%;
}

.empty {
  text-align: center;
  color: #666;
}

.heroes-container {
  display: flex;
  flex-direction: column;
  gap: 12px;
  min-width: 0;
}

.attr-row {
  display: flex;
  align-items: flex-start;
  width: 100%;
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
  color: indianred;
  text-shadow: 0 0 10px rgba(255, 100, 100, 0.3);
}

.attr-agi {
  color: darkgreen;
  text-shadow: 0 0 10px rgba(100, 200, 100, 0.3);
}

.attr-int {
  color: cornflowerblue;
  text-shadow: 0 0 10px rgba(100, 150, 255, 0.3);
}

.attr-uni {
  color: lightgoldenrodyellow;
  text-shadow: 0 0 10px rgba(200, 200, 100, 0.3);
}

.heroes-list {
  display: flex;
  flex-wrap: wrap;
  gap: 2px;
  flex-grow: 1;
}

.hero-card {
  flex: 0 0 94px;
  border-radius: 4px;
  overflow: hidden;
  cursor: pointer;
  display: flex;
  flex-direction: column;
}

/* Filters */
.filters {
  display: flex;
  flex-direction: column;
  width: 100%;
  flex-shrink: 0;
  gap: 20px;
}

.filter-subtitle {
  text-align: initial;
  padding-left: 4px;
}

.filter-checkbox {
  margin-top: -4px;
  margin-bottom: -4px;
  font-weight: bold;
  color: rgb(var(--v-theme-primary));
}

.filter-checkbox:hover {
  color: rgb(var(--v-theme-subtitle));
}
</style>

