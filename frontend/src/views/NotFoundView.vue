<template>
  <div class="container">
    <div class="not-found">
      <h1>404 — Page Not Found</h1>
      <p>The page you are looking for doesn’t exist or has been moved.</p>
      <RouterLink class="home-button" :to="{ name: 'Games' }">Go to Home</RouterLink>
    </div>
  </div>
</template>

<script setup lang="ts">
</script>

<style scoped>
.not-found {
  min-height: 80vh;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
  gap: 12px;
  padding: 24px;
}

h1 {
  margin: 0;
  font-size: 32px;
  line-height: 1.2;
}

p {
  margin: 0 0 12px 0;
  color: #666;
}

.home-button {
  display: inline-block;
  padding: 10px 16px;
  background: rgb(var(--v-theme-primary));
  color: white;
  border-radius: 6px;
  text-decoration: none;
  transition: background 0.2s ease-in-out;
}

.home-button:hover {
  background: rgb(var(--v-theme-primary-darken-1));
}


</style>