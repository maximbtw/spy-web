<script setup>
import {RouterView} from 'vue-router'
import 'vuetify/styles'
import '@mdi/font/css/materialdesignicons.css'

</script>

<template>
  <v-app>
    <RouterView/>
  </v-app>
</template>

<style>
* {
  box-sizing: border-box;
}

body {
  margin: 0;
  font-family: system-ui, -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Oxygen, Ubuntu, Cantarell, sans-serif;
}
</style>
