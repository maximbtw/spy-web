<template>
  <div class="time-picker">
    <v-slider
        :model-value="modelValue"
        @update:model-value="handleSliderChange"
        :min="min"
        :max="max"
        :step="step"
        hide-details
        class="time-picker-slider"
        color="#D94A53"
    >
      <template v-slot:append>
        <v-text-field
            v-model="timeAsText"
            @blur="applyTimeText"
            @keyup.enter="applyTimeText"
            @keypress="isAllowedInput"
            density="compact"
            type="text"
            hide-details
            single-line
            class="time-picker-input"
            variant="solo"
            :maxlength="5"
        ></v-text-field>
      </template>
    </v-slider>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch } from 'vue';

interface TimePickerProps {
  modelValue: number;
  min?: number;
  max?: number;
  step?: number;
}

const props = withDefaults(defineProps<TimePickerProps>(), {
  min: 60,
  max: 3600,
  step: 15,
});

const emit = defineEmits(['update:modelValue']);
const timeTextRef = ref('');

const isAllowedInput = (event: KeyboardEvent) => {
  const key = event.key;

  const allowedChars = /[0-9:]/;

  const allowedKeys = [
    'Backspace', 'Tab', 'Enter', 'Delete',
    'ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown'
  ];

  if (
      !allowedChars.test(key) &&
      !allowedKeys.includes(key) &&
      !event.ctrlKey && !event.metaKey
  ) {
    event.preventDefault();
    return;
  }

  if (key === ':' && timeTextRef.value.includes(':')) {
    event.preventDefault();
  }
};


const formatSecondsToMMSS = (totalSeconds: number): string => {
  const safeSeconds = Math.max(0, totalSeconds);
  const minutes = Math.floor(safeSeconds / 60);
  const seconds = safeSeconds % 60;
  const paddedMinutes = String(minutes).padStart(1, '0');
  const paddedSeconds = String(seconds).padStart(2, '0');
  return `${paddedMinutes}:${paddedSeconds}`;
};

const parseMMSS = (text: string, minSec: number): number => {
  const parts = text.split(':').map(p => parseInt(p.trim()) || 0).reverse();

  let seconds = 0;
  if (parts.length === 1) {
    seconds = parts[0];
  } else if (parts.length >= 2) {
    const inputSeconds = parts[0];
    const inputMinutes = parts[1];
    seconds = inputMinutes * 60 + inputSeconds;
  }

  let boundedValue = Math.min(props.max, Math.max(minSec, seconds));
  return Math.round(boundedValue / props.step) * props.step;
};

watch(() => props.modelValue, (newVal) => {
  if (document.activeElement?.className.indexOf('dota-time-input') === -1) {
    timeTextRef.value = formatSecondsToMMSS(newVal);
  }
}, { immediate: true });

const timeAsText = computed({
  get: () => timeTextRef.value,
  set: (val: string) => {
    timeTextRef.value = val;
  }
});

const applyTimeText = () => {
  const parsedSeconds = parseMMSS(timeTextRef.value, props.min);
  emit('update:modelValue', parsedSeconds);
  timeTextRef.value = formatSecondsToMMSS(parsedSeconds);
};

const handleSliderChange = (newValue: number) => {
  emit('update:modelValue', newValue);
  timeTextRef.value = formatSecondsToMMSS(newValue);
};

</script>

<style scoped>
.time-picker{
  display: flex;
  justify-content: space-between;
}

.time-picker :deep(.v-input) {
  margin-right: 0 !important;
  padding-left: 0 !important;
  padding-right: 0 !important;
}

.time-picker-slider :deep(.v-input__control) {
  padding-right: 0 !important;
}

.time-picker-slider :deep(.v-slider) {
  padding-right: 0 !important;
}

.time-picker-slider {
  width: calc(100% - 80px);
}

.time-picker-input {
  width: 70px;
}

.time-picker-input :deep(.v-field) {
  background-color: var(--bg-gradient-start) !important;
  color: var(--title-color) !important;
  border: 2px solid var(--modal-border) !important;
  border-radius: 8px;
  padding: 0 !important;
  transition: all 0.2s ease-in-out;
}

.time-picker-input :deep(.v-field):hover {
  border-color: var(--primary-color) !important;
  animation: box-glow 1.2s ease-in-out infinite alternate;
  cursor: pointer;
}

.time-picker-input :deep(input) {
  color: var(--title-color) !important;
  text-align: center;
  font-size: 1.1em;
  padding: 0 5px !important;
}

</style>