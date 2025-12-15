<template>
  <div class="player-card" :class="{ offline: !player.isConnected }">
    <div class="card-content">
      <div class="avatar-wrapper">
        <img
            :src="player.avatarUrl"
            alt="Avatar"
            class="avatar"
        />
        <v-icon
            v-if="!player.isConnected"
            class="offline-icon"
            color="error"
        >
          mdi-wifi-off
        </v-icon>
      </div>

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
  border: 2px solid rgb(var(--v-theme-border));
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

.player-card.offline {
  opacity: 0.75;
}

.avatar-wrapper {
  position: relative;
}

.player-card.offline .avatar {
  filter: grayscale(100%) brightness(0.2);
}

.offline-icon {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
}
</style>