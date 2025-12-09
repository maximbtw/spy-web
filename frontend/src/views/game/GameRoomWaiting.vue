<template>
  <p class="status-text">Waiting for players</p>
  <div class="players-container">
    <div
        v-for="player in game.players"
        :key="player.userId"
        :class="['player-card', { inactive: !player.isActive }]"
    >
      <img :src="player.avatarUrl" alt="Avatar" class="avatar" />
      <div class="player-info">
        <span class="username">{{ player.username }}</span>
        <span class="state">
            {{ player.isActive ? '' : 'Disconnected' }}
          </span>
      </div>
      <span v-if="player.isHost" class="host-badge">Host</span>
    </div>
  </div>
</template>

<script setup lang="ts">
import {useGameStore} from "../../stores/gameStore.ts";
import {computed} from "vue";

const gameStore = useGameStore()

const game = computed(() => gameStore.gameRoom!)

</script>

<style scoped>
.status-text {
  font-size: 1.2rem;
  margin-bottom: 12px;
  font-weight: 500;
}

.players-container {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
}

.player-card {
  display: flex;
  align-items: center;
  background: #f5f5f5;
  padding: 8px 12px;
  border-radius: 8px;
  width: 200px;
  transition: all 0.2s;
}

.player-card.inactive {
  filter: grayscale(100%);
  opacity: 0.6;
}

.avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  margin-right: 12px;
  object-fit: cover;
}

.player-info {
  display: flex;
  flex-direction: column;
  flex-grow: 1;
}

.username {
  font-weight: 600;
}

.state {
  font-size: 0.85rem;
  color: #555;
}

.host-badge {
  background-color: #ffcc00;
  color: #000;
  font-size: 0.7rem;
  padding: 2px 6px;
  border-radius: 4px;
  margin-left: 8px;
}
</style>