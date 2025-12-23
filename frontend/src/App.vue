<template>
  <v-app>
    <v-overlay
        :model-value="loadingStore.isAnyLoading"
        class="align-center justify-center app-global-overlay"
        persistent
        scrim="#000000"
        :opacity="0.7"
        :z-index="11000"
    >
      <v-progress-circular
          indeterminate
          color="primary"
          size="64"
      ></v-progress-circular>
    </v-overlay>

    <v-main>
      <RouterView />
    </v-main>

    <AppNotificationWidget />
  </v-app>
</template>

<script setup>
import {RouterView} from 'vue-router'
import 'vuetify/styles'
import '@mdi/font/css/materialdesignicons.css'
import AppNotificationWidget from "./components/AppNotificationWidget.vue";
import {useLoadingStore} from "./stores/loadingStore.ts";

const loadingStore = useLoadingStore();
</script>

<style>
.app-global-overlay :deep(.v-overlay__scrim) {
  backdrop-filter: blur(4px);
  transition: backdrop-filter 0.3s ease-in-out;
}
</style>
