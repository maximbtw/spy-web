<template>
  <div v-if="viewModel.isTargetSelected && viewModel.selectedDota2Hero" class="modal-overlay">
    <div class="modal">
      <h2 class="modal-title">{{$t('game.confirmTargetTitle')}}</h2>
      <Dota2HeroListCard
          class="target-hero-card"
          :key="viewModel.selectedDota2Hero.id"
          :item="viewModel.selectedDota2Hero"
          :spy-mode="false"/>

      <div class="modal-actions">
        <v-btn class="btn-secondary" variant="flat" @click="handleBack">{{$t('common.back')}}</v-btn>
        <v-btn class="btn-primary" variant="elevated" @click="handleConfirm">{{$t('common.confirm')}}</v-btn>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import {useGameViewModel} from "../../../viewModels/gameViewModel.ts";
import {useGameStore} from "../../../stores/gameStore.ts";
import Dota2HeroListCard from "../../../components/dota2HeroList/Dota2HeroListCard.vue";

const viewModel = useGameViewModel();
const gameStore = useGameStore();

async function handleConfirm() {
  const target = viewModel.selectedDota2Hero
  if (!target || !await gameStore.selectTarget(target.id)) return

  viewModel.hideConfirmationSelectModal()
}

function handleBack() {
  viewModel.hideConfirmationSelectModal()
}
</script>

<style scoped>
/* ========================================================================
   1. ОБЩИЙ ОВЕРЛЕЙ (Полный экран, размытие)
   ======================================================================== */
.modal-overlay {
  background-color: rgba(0, 0, 0, 0.85);
  z-index: 9999;
}

.modal {
  min-width: 400px;
  min-height: 500px;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  align-items: center;
}

.modal-title {
  font-size: 1.5rem;
  font-weight: 800;
  text-transform: uppercase;
  margin-bottom: 20px;
  padding: 5px 10px;
  color: rgb(var(--v-theme-primary));
  border-bottom: 2px solid rgb(var(--v-theme-primary));
}

/* ========================================================================
   3. КАРТОЧКА ГЕРОЯ ВНУТРИ МОДАЛА
   ======================================================================== */
.target-hero-card {
  height: 300px;
  margin-bottom: 20px;
  box-shadow: none;
  background: rgb(var(--v-theme-background));
}
.target-hero-card:hover {
   transform: none !important;
 }

/* ========================================================================
   4. ДЕЙСТВИЯ (Кнопки)
   ======================================================================== */
.modal-actions {
  display: flex;
  gap: 12px;
  margin-top: 36px;
}

.modal-actions .btn-primary,
.modal-actions .btn-secondary {
  flex: 1;
}

</style>