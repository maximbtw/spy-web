<script setup>
import {RouterView} from 'vue-router'
import 'vuetify/styles'
import '@mdi/font/css/materialdesignicons.css'
import AppNotificationWidget from "./components/AppNotificationWidget.vue";

</script>

<template>
  <v-app>
    <RouterView/>
    <AppNotificationWidget />
  </v-app>
</template>

<style>

</style>
