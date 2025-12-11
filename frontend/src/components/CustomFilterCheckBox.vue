<template>
  <label class="custom-check-box-item-label" :for="id">
    <input
        class="hidden-checkbox-input"
        type="checkbox"
        :id="id"
        :checked="props.modelValue"
        @change="toggle"
    />
    <div class="visual-custom-check-box-container">
      <div class="custom-check-box-flipper">
        <div class="custom-check-box-front">
          <svg class="front-icon" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" d="M21 21l-5.197-5.197m0 0A7.5 7.5 0 105.196 5.196a7.5 7.5 0 0010.607 10.607z"></path>
          </svg>
        </div>
        <div class="custom-check-box-back">
          <svg class="back-icon" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" d="M4.5 12.75l6 6 9-13.5"></path>
          </svg>
        </div>
      </div>
    </div>
    <span class="custom-check-box-text-content">{{ label }}</span>
  </label>
</template>

<script setup lang="ts">
interface Props {
  modelValue: boolean
  label: string
  id: string       // добавляем уникальный id через props
}

const props = defineProps<Props>()
const emit = defineEmits(['update:modelValue'])

function toggle() {
  emit('update:modelValue', !props.modelValue)
}
</script>

<style scoped>

.hidden-checkbox-input {
  position: absolute;
  opacity: 0;
  width: 0;
  height: 0;
}

.custom-check-box-item-label {
  display: flex;
  align-items: center;
  cursor: pointer;
  padding: 6px;
  border-radius: 8px;
  margin-bottom: 12px;
  -webkit-tap-highlight-color: transparent;
  transition: background-color 0.3s ease;
}


.visual-custom-check-box-container {
  position: relative;
  width: 28px;
  height: 28px;
  flex-shrink: 0;
  margin-right: 16px;
  perspective: 800px;
}

.custom-check-box-flipper {
  position: absolute;
  width: 100%;
  height: 100%;
  transform-style: preserve-3d;
  transition: transform 0.7s cubic-bezier(0.7, 0, 0.2, 1);
}

.custom-check-box-front,
.custom-check-box-back {
  position: absolute;
  width: 100%;
  height: 100%;
  backface-visibility: hidden;
  -webkit-backface-visibility: hidden;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 4px;
}

.custom-check-box-front {
  background-color: #1c1b1a;
  box-shadow: inset 0 1px 3px rgba(0, 0, 0, 0.7);
}

.front-icon {
  width: 16px;
  height: 16px;
  stroke: #52504d;
  stroke-width: 2;
}

.custom-check-box-back {
  background-image: radial-gradient(circle, #ffc857, #fb923c);
  box-shadow: 0 0 15px rgba(251, 146, 60, 0.6),
  inset 0 1px 2px rgba(255, 255, 255, 0.3);
  transform: rotateX(180deg);
}

.back-icon {
  width: 18px;
  height: 18px;
  stroke: #4d2d00;
  stroke-width: 2.5;
}

.custom-check-box-text-content {
  font-weight: 500;
  color: #9e9a94;
  transition: color 0.5s ease;
}

.hidden-checkbox-input:checked ~ .visual-custom-check-box-container .custom-check-box-flipper {
  transform: rotateX(-180deg);
}

.hidden-checkbox-input:checked ~ .custom-check-box-text-content {
  color: #ffc857;
  text-shadow: 0 0 5px rgba(251, 146, 60, 0.5);
}

.hidden-checkbox-input:focus-visible
~ .visual-custom-check-box-container
.custom-check-box-flipper
.custom-check-box-front {
  outline: 2px solid #fb923c;
  outline-offset: 2px;
}


</style>