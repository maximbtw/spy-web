<template>
  <main class="game-layout">
    <div class="players-section">
      <h3>Players</h3>
      <div class="players-container">
        <div class="player-card-wrapper" v-for="player in viewModel.players" :key="player.userId">
          <PlayerCard :player="player"/>
          <div class="player-points">
            Points: <span>{{ player.points }}</span>
          </div>
          <v-btn
              v-if="player.userId != viewModel.me.userId"
              :disabled="!viewModel.canVote"
              @click="gameStore.startVoting(player.userId)"
              class="accuse-btn"
              color="primary"
              variant="text"
          >Accuse
          </v-btn>
        </div>
      </div>
    </div>

    <div class="game-status-header">
      <GameTimer class="game-timer"></GameTimer>

      <div class="role-display" :class="{'is-spy': viewModel.me.isSpy}">
        <h2 class="role-title"  :class="{'is-spy': viewModel.me.isSpy}">
          <span v-if="viewModel.me.isSpy">YOU ARE THE SPY!</span>
          <span v-else>target</span>
        </h2>

        <div class="role-content">
          <p v-if="viewModel.me.isSpy" class="spy-instruction">
            Distract the players and hide your identity.
          </p>

          <Dota2HeroListCard
              v-else-if="viewModel.dataPuck == GameDataPack.DotaHeroes"
              class="target-hero-card"
              :key="viewModel.spyTargetDota2Hero.id"
              :item="viewModel.spyTargetDota2Hero"
              :spy-mode="false"
          />
        </div>
      </div>
    </div>

    <Dota2HeroList
        :spy-mode="viewModel.me.isSpy"
        class="hero-list-section"
        @selectCard="handleCardSelect"
    ></Dota2HeroList>

  </main>

  <GameVoteModal/>
  <ConfirmationSelectTargetModal/>
</template>

<script setup lang="ts">
import {useGameViewModel} from "../../viewModels/gameViewModel.ts";
import Dota2HeroList from "../../components/dota2HeroList/Dota2HeroList.vue";
import PlayerCard from "../../components/PlayerCard.vue";
import Dota2HeroListCard from "../../components/dota2HeroList/Dota2HeroListCard.vue";
import GameTimer from "../../components/GameTimer.vue";
import {GameDataPack} from "../../types/game/gameDataPack.ts";
import {useGameStore} from "../../stores/gameStore.ts";
import GameVoteModal from "./modals/GameVoteModal.vue";
import ConfirmationSelectTargetModal from "./modals/ConfirmationSelectTargetModal.vue";

const gameStore = useGameStore();
const viewModel = useGameViewModel();

function handleCardSelect(id: number) {
  viewModel.showConfirmationSelectModal(id);
}
</script>

<style scoped>
.game-layout {
  display: flex;
  flex-wrap: wrap;
  gap: 24px;
  margin: 0 auto;
  padding: 20px 20px;
  width: 100%;
}

/* ----------------------------------- */
/* 1. Блок игроков (СЛЕВА, 2/3 ширины) */
/* ----------------------------------- */
.players-section {
  flex: 2 1 auto;
  min-width: 400px;
  padding: 15px;
  background: rgb(var(--v-theme-background));
  border-radius: 12px;
}

/* ----------------------------------- */
/* 2. Блок статуса (СПРАВА, 1/3 ширины) */
/* ----------------------------------- */
.game-status-header {
  flex: 1 1 auto;
  min-width: 250px;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 20px;
  padding: 15px;
  border-radius: 12px;
}

/* ----------------------------------- */
/* 3. Список Героев (ВНИЗУ, 100% ширины) */
/* ----------------------------------- */
.hero-list-section {
  width: 100%;
  margin-top: 10px;
}

/* ----------------------------------- */
/* Стили статуса (Шпион / Цель) */
/* ----------------------------------- */
.role-display {
  padding: 15px;
  border-radius: 8px;
  text-align: center;
  transition: all 0.3s ease;
}

.role-title {
  font-size: 1.4rem;
  font-weight: 700;
  margin-bottom: 10px;
  text-transform: uppercase;
}

.role-title.is-spy{
  color: #D94A53 !important;
  animation: text-glow-spy 2s infinite alternate;
}

@keyframes text-glow-spy {
  from {
    text-shadow:
        0 0 6px #D94A53,
        0 0 10px #D94A53;
  }
  to {
    text-shadow:
        0 0 10px #D94A53,
        0 0 20px #D94A53;
  }
}

.spy-instruction {
  font-size: 1.1em;
}

.target-hero-card {
  width: 100%;
  max-width: 150px;
  height: auto;
  margin: 0 auto;
  box-shadow: none !important;
  background: rgb(var(--v-theme-background));
}
.target-hero-card:hover {
  transform: none !important;
}

/* ----------------------------------- */
/* Стили списка игроков */
/* ----------------------------------- */
.players-section h3 {
  margin-bottom: 10px;
  font-size: 1.2rem;
  border-bottom: 1px solid rgb(var(--v-theme-surface));
  padding-bottom: 5px;
}

.players-container {
  display: flex;
  flex-wrap: wrap;
  gap: 15px;
  justify-content: flex-start;
}

.player-card-wrapper {
  display: flex;
  flex-direction: column;
  align-items: center;
  flex: 0 0 auto;
  min-width: 120px;
}

.player-points {
  font-size: 0.8em;
  margin-bottom: 4px;
}

.player-points span {
  font-size: 1.1em;
  font-weight: 700;
}


</style>