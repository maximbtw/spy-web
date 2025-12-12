<template>
  <GameVoteModal/>

  <main class="main-content">
    <div class="top-container">
      <div class="game-info">
        <GameTimer></GameTimer>
        <div v-if="viewModel.me.isSpy">
          Ты шпион!
        </div>
        <div v-else>
          <Dota2HeroListCard
              v-if="viewModel.dataPuck == GameDataPack.DotaHeroes"
              class="target-hero"
              :key="viewModel.spyTargetDota2Hero.id"
              :item="viewModel.spyTargetDota2Hero"
          />
        </div>
      </div>

      <div class="info-container">
        <div class="players-container">
          <div class="player" v-for="player in viewModel.players" :key="player.userId">
            <PlayerCard :player="player" />
            <button
                v-if="player.userId != viewModel.me.userId"
                :disabled="!viewModel.canVote"
                @click="gameStore.startVoting(player.userId)">Accuse</button>
          </div>
        </div>

      </div>
    </div>
    <Dota2HeroList :spy-mode="!viewModel.me.isSpy"></Dota2HeroList>
  </main>
</template>

<script setup lang="ts">
import {useGameViewModel} from "../../viewModels/gameViewModel.ts";
import Dota2HeroList from "../../components/dota2HeroList/Dota2HeroList.vue";
import PlayerCard from "../../components/PlayerCard.vue";
import Dota2HeroListCard from "../../components/dota2HeroList/Dota2HeroListCard.vue";
import GameTimer from "../../components/GameTimer.vue";
import {GameDataPack} from "../../types/game/gameDataPack.ts";
import {useGameStore} from "../../stores/gameStore.ts";
import GameVoteModal from "./vote/GameVoteModal.vue";

const gameStore = useGameStore();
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

.top-container{
  display: flex;
  justify-content: left;
}

.game-info{
  padding: 10px;
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.target-hero{
  width: 120px;
  height: 60px;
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
  padding-top: 30px;
}

.player{
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
}

</style>
