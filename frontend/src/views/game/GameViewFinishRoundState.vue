<template>
  <div class="modal-overlay">
    <main class="modal">
      <h1 class="summary-title">
        {{ viewModel.roundDetails?.resultMessage }}
      </h1>

      <div class="players-grid">
        <div
            class="player-card"
            v-for="(item, index) in sortedItems"
            :key="item.userId"
            :style="{ '--delay': index }"
        >
          <div class="avatar-container">
            <PlayerCard
                :player="viewModel.getPlayer(item.userId)!"
                class="player-avatar"
            />
          </div>

          <div class="score-container">
            <div
                class="delta-badge"
                :class="(item.finalPoints - item.initialPoints) >= 0 ? 'badge-positive' : 'badge-negative'"
            >
              <v-icon size="14" class="mr-1">
                {{ (item.finalPoints - item.initialPoints) >= 0
                  ? 'mdi-trending-up'
                  : 'mdi-trending-down' }}
              </v-icon>
              {{ (item.finalPoints - item.initialPoints) >= 0 ? '+' : '' }}
              {{ item.finalPoints - item.initialPoints }}
            </div>

            <div class="score-segment">
              <span class="score-label">Was</span>
              <span class="score-value was">{{ item.initialPoints }}</span>
            </div>

            <div class="score-divider">
              <v-icon icon="mdi-chevron-right" color="primary" size="20" />
            </div>

            <div class="score-segment">
              <span class="score-label">Now</span>
              <span class="score-value now">{{ item.finalPoints }}</span>
            </div>
          </div>
        </div>
      </div>

      <div class="modal-actions">
        <v-btn
            size="large"
            min-width="140"
            color="secondary"
            variant="flat"
            @click="handleCancel"
            class="btn-secondary"
        >
          Leave
        </v-btn>

        <v-btn
            size="large"
            min-width="200"
            color="primary"
            variant="elevated"
            :disabled="!viewModel.me?.isHost"
            @click="handleStartRound"
            class="btn-primary"
        >
          Continue
        </v-btn>
      </div>
    </main>
  </div>
</template>


<script setup lang="ts">
import {useGameViewModel} from "../../viewModels/gameViewModel.ts";
import {useGameStore} from "../../stores/gameStore.ts";
import PlayerCard from "../../components/PlayerCard.vue";
import {computed} from "vue";

const gameStore = useGameStore();
const viewModel = useGameViewModel();

const sortedItems = computed(() => {
  return [...(viewModel.roundDetails?.items ?? [])]
      .sort((a, b) => b.finalPoints - a.finalPoints);
});

async function handleStartRound(): Promise<void> {
  await gameStore.startRound()
}

async function handleCancel(): Promise<void> {
  await gameStore.leaveRoom()
}
</script>

<style scoped>
.summary-title {
  color: rgb(var(--v-theme-primary));
  border-bottom: 2px solid rgb(var(--v-theme-primary));
  text-transform: uppercase;
  font-size: 2rem;
  letter-spacing: 3px;
  font-weight: 800;
  margin-bottom: 24px;
  text-align: center;
}

.modal {
  display: flex;
  flex-direction: column;
  align-items: center;

  width: 100%;
  max-width: 1000px;
  max-height: 70vh;
}

.players-grid {
  display: flex;
  flex-wrap: wrap;
  justify-content: space-evenly;
  overflow-y: auto;
  overflow-x: hidden;
  padding: 8px 4px;

  flex: 1;
}

.player-card {
  position: relative;
  flex: 0 0 200px;

  display: flex;
  flex-direction: column;
  align-items: center;

  border-radius: 8px;

  animation: cardAppear 0.4s both;
  animation-delay: calc(var(--delay) * 0.08s);
}

@keyframes cardAppear {
  from { opacity: 0; transform: translateY(12px); }
  to { opacity: 1; transform: translateY(0); }
}

/* AVATAR */
.avatar-container {
  position: relative;
  margin-bottom: 8px;
}

/* SCORE */
.score-container {
  position: relative;
  display: flex;
  align-items: center;
  justify-content: space-around;

  width: 100%;
  padding: 8px 14px;

  background: rgb(var(--v-theme-background));
  border-radius: 12px;
  border: 1px solid rgba(255,255,255,0.05);
}

/* DELTA */
.delta-badge {
  position: absolute;
  top: 0;
  right: 0;
  transform: translate(40%, -40%);

  padding: 4px 6px;
  border-radius: 20px;
  font-size: 0.75rem;
  font-weight: 900;
  display: flex;
  align-items: center;
  box-shadow: 0 4px 10px rgba(0,0,0,0.3);
}

.badge-positive { background: rgb(var(--v-theme-success)); color: white;  }
.badge-negative { background: rgb(var(--v-theme-error)); color: white;  }

/* SCORE TEXT */
.score-segment {
  display: flex;
  flex-direction: column;
  align-items: center;
}

.score-label {
  font-size: 0.65rem;
  text-transform: uppercase;
  opacity: 0.6;
}

.score-value.was {
  font-size: 0.85rem;
  opacity: 0.6;
  text-decoration: line-through;
}

.score-value.now {
  font-size: 1.15rem;
  font-weight: 700;
}

.modal-actions {
  display: flex;
  gap: 12px;
  margin: 24px 0 8px;
}

</style>