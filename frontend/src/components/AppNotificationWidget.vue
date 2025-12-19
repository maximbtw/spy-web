<template>
  <div class="notification-wrapper">
    <TransitionGroup name="slide">
      <div
          v-for="item in store.notifications"
          :key="item.id"
          class="notification-toast"
          :class="item.type"
      >
        <div class="content">
          <v-icon class="mr-2" color="white">
            {{ getIcon(item.type) }}
          </v-icon>
          <span class="text">{{ item.message }}</span>
        </div>

        <v-btn
            icon="mdi-close"
            variant="text"
            size="small"
            color="white"
            @click="store.removeNotification(item.id)"
        />
      </div>
    </TransitionGroup>
  </div>
</template>

<script setup lang="ts">
import { useNotificationStore } from '../stores/notificationStore'

const store = useNotificationStore()

const getIcon = (type: string) => {
  switch (type) {
    case 'error': return 'mdi-alert-circle'
    case 'warning': return 'mdi-alert'
    case 'success': return 'mdi-check-circle'
    default: return 'mdi-information'
  }
}
</script>

<style scoped>
.notification-wrapper {
  position: fixed;
  top: 20px;
  right: 20px;
  z-index: 9999;
  display: flex;
  flex-direction: column;
  gap: 10px;
  width: 320px;
}

.notification-toast {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 12px 16px;
  border-radius: 8px;
  color: white;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.3);
  font-weight: 600;
}

/* Динамические цвета на основе вашего конфига */
.notification-toast.error {
  background-color: rgb(var(--v-theme-error));
}

.notification-toast.warning {
  background-color: rgb(var(--v-theme-warning));
}

.notification-toast.success {
  background-color: rgb(var(--v-theme-success));
}

.slide-enter-active, .slide-leave-active {
  transition: all 0.4s cubic-bezier(0.4, 0, 0.2, 1);
}

.slide-enter-from {
  opacity: 0;
  transform: translateX(100%);
}

.slide-leave-to {
  opacity: 0;
  transform: scale(0.9);
}
</style>