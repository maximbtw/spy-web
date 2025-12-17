<template>
  <div class="scroll-pointer">▼</div>
  <div class="scroll-container">
    <div class="icon-scroll">
      <div class="icon-scroll-track">
        <span v-for="(hero, index) in [...heroes, ...heroes]" :key="index" :class="`d2mh d2mh-${hero}`"></span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import '../assets/dota2heroes.css'

const heroes = Array.from({length: 120}, (_, i) => i)
</script>

<style scoped>
.scroll-pointer {
  text-align: center;
  font-size: 0.8em;
  margin-bottom: 4px;
  opacity: 0.6;
  letter-spacing: 2px;
}

.scroll-container {
  border: 2px solid rgb(var(--v-theme-border));
  border-radius: 12px;
  padding: 8px;
  margin-bottom: 12px;
  box-shadow: 0 4px 15px var(rgba(0, 0, 0, 0.1)), inset 0 1px 0 var(rgba(0, 0, 0, 0.08)), inset 0 0 20px var(rgba(0, 0, 0, 0.05));
  overflow: hidden;
  position: relative;
  background:
      linear-gradient(135deg,
      rgb(var(--v-theme-background, 18, 18, 18)) 0%,
      rgb(var(--v-theme-background-darken-1, 32, 32, 32)) 40%,
      rgb(var(--v-theme-background-darken-3, 24, 24, 24)) 100%),

      repeating-linear-gradient(
          45deg,
          rgba(255,255,255,0.02) 0px,
          rgba(255,255,255,0.02) 1px,
          transparent 1px,
          transparent 3px
      );
  width: 100%;
}

.icon-scroll {
  width: 100%;
  overflow: hidden;
  height: 32px;
  position: relative;
  user-select: none;
  -webkit-user-select: none;
  -moz-user-select: none;
  -ms-user-select: none;
  margin: 0;
  padding: 0;
}

.icon-scroll::before,
.icon-scroll::after {
  content: '';
  position: absolute;
  top: 0;
  width: 60px;
  height: 100%;
  z-index: 1;
  pointer-events: none;
}

.icon-scroll::before {
  left: 0;
  background: linear-gradient(to right, var(rgba(26, 26, 26, 1)), transparent);
}

.icon-scroll::after {
  right: 0;
  background: linear-gradient(to left, var(rgba(26, 26, 26, 1)), transparent);
}

.icon-scroll-track {
  display: flex;
  gap: 8px;
  animation: scroll 52s linear infinite;
  will-change: transform;
  transform: translateZ(0);
  backface-visibility: hidden;
}

@keyframes scroll {
  0% {
    transform: translateX(0);
  }
  100% {
    transform: translateX(calc(-32px * 139 - 8px * 139));
  }
  100.1% {
    transform: translateX(0);
  }
}
</style>