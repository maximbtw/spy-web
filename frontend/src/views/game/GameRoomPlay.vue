<template>
  <main class="main-content">
    <div class="timer">
      Отсалось: {{ viewModel.formattedRoundTimeLeft }} / {{ viewModel.formattedRoundTimeTotal }}
    </div>

    <div class="info-container">
      <div class="players-container">
        <PlayerCard
            v-for="player in viewModel.players"
            :key="player.userId"
            :player="player"/>
      </div>

      <div v-if="viewModel.me.isSpy">
        Ты шпион!
      </div>
      <div v-else>
        <Dota2HeroListCard
            class="hero-card"
            :key="viewModel.spyTargetDota2Hero.id"
            :item="viewModel.spyTargetDota2Hero"
        />
      </div>

    </div>
    <Dota2HeroList :spy-mode="viewModel.me.isSpy"></Dota2HeroList>
  </main>
</template>

<script setup lang="ts">
import {useGameViewModel} from "../../viewModels/gameViewModel.ts";
import Dota2HeroList from "../../components/dota2HeroList/Dota2HeroList.vue";
import PlayerCard from "../../components/PlayerCard.vue";
import Dota2HeroListCard from "../../components/dota2HeroList/Dota2HeroListCard.vue";

const viewModel = useGameViewModel();

</script>

<style scoped>
.main-content {
  display: flex;
  flex-direction: column;
  gap: 20px;
  width: 100%;
  min-height: 100vh;
}

.timer {
  color: var(--text-color);
  padding: 16px;
  text-align: center;
}

.info-container{
  display: flex;
  justify-content: space-between;
}

.players-container {
  display: flex;
  flex-direction: row;
  gap: 12px;
  align-items: flex-start;
  justify-content: center;
  flex-wrap: wrap;
  margin-bottom: 16px;
}

</style>
