<template>
  <div class="player-card">
    <div class="card-content">
      <img
          :src="player.avatarUrl"
          alt="Avatar"
          class="avatar"
          :class="{ inactive: !player.isActive }"
      />
      <div class="player-info">
        <span class="username">{{ player.username }}</span>
      </div>
    </div>
    <img v-if="player.isHost" class="host-badge" :src="star" alt="Host Badge"/>
  </div>
</template>

<script setup lang="ts">
import {GameRoomPlayer} from "../types/game/gameRoomPlayer.ts";
import star from '../assets/star.png';

interface Props {
  player: GameRoomPlayer
}

withDefaults(defineProps<Props>(), {})

</script>

<style scoped>
.player-card {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 12px;
  width: 100px;
  transition: all 0.15s ease;
  position: relative;
  user-select: none;
}

.player-card:hover {
  transform: translateY(-2px);
}

.card-content {
  display: flex;
  flex-direction: column;
  align-items: center;
  width: 100%;
}

.avatar {
  width: 60px;
  height: 60px;
  border-radius: 50%;
  margin-bottom: 8px;
  object-fit: cover;
  border: 2px solid var(--dota-scroll-border);
}
.avatar.inactive {
  filter: grayscale(100%);
  opacity: 0.5;
}

.player-info {
  display: flex;
  flex-direction: column;
  align-items: center;
  width: 100%;
}

.username {
  font-weight: 600;
  color: var(--dota-subtitle-color);
  font-size: 0.85em;
  text-align: center;
  word-break: break-word;
}

.host-badge {
  position: absolute;
  top: 0;
  left: 50%;
  transform: translateX(-50%);
  width: 20px;
  height: 20px;
  opacity: 1;
}
</style>