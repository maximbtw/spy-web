<template>
  <div class="characters-container">
    <div v-if="gameStore.loading" class="loading">
      <p>Loading characters...</p>
    </div>

    <div v-else-if="gameStore.error" class="error">
      <p>{{ gameStore.error }}</p>
    </div>

    <div v-else-if="gameStore.characterTypes.length === 0" class="empty">
      <p>No characters found</p>
    </div>

    <div v-else class="characters-by-type">
      <div
        v-for="type in gameStore.characterTypes"
        :key="type"
        class="type-section"
      >
        <h2 class="type-title">{{ type }}</h2>
        <div class="characters-grid">
          <div
            v-for="character in gameStore.charactersByType[type]"
            :key="character.id"
            class="character-card"
          >
            <div class="character-image">
              <img
                :src="character.imageUrl"
                :alt="character.localized_name"
                @error="handleImageError"
              />
            </div>
            <div class="character-info">
              <h3 class="character-name">{{ character.localized_name }}</h3>
              <p class="character-attr">{{ character.primary_attr }}</p>
              <p class="character-attack">{{ character.attack_type }}</p>
              <div class="character-roles">
                <span
                  v-for="role in character.roles"
                  :key="role"
                  class="role-badge"
                >
                  {{ role }}
                </span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useGameStore } from '../stores/gameStore'

const gameStore = useGameStore()

onMounted(async () => {
  if (gameStore.characters.length === 0) {
    await gameStore.loadCharacters()
  }
})

function handleImageError(event: Event): void {
  const img = event.target as HTMLImageElement
  img.src = 'https://via.placeholder.com/256?text=No+Image'
}
</script>

<style scoped>
.characters-container {
  padding: 24px;
  max-width: 1400px;
  margin: 0 auto;
}

.loading,
.error,
.empty {
  text-align: center;
  padding: 48px;
  color: #666;
}

.error {
  color: #dc2626;
}

.characters-by-type {
  display: flex;
  flex-direction: column;
  gap: 32px;
}

.type-section {
  margin-bottom: 32px;
}

.type-title {
  font-size: 1.8em;
  font-weight: 700;
  color: #333;
  margin: 0 0 20px 0;
  padding-bottom: 12px;
  border-bottom: 3px solid #667eea;
}

.characters-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 20px;
}

.character-card {
  background: white;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  transition: transform 0.2s, box-shadow 0.2s;
  cursor: pointer;
}

.character-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 4px 16px rgba(0, 0, 0, 0.15);
}

.character-image {
  width: 100%;
  height: 200px;
  overflow: hidden;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  display: flex;
  align-items: center;
  justify-content: center;
}

.character-image img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.character-info {
  padding: 16px;
}

.character-name {
  margin: 0 0 8px 0;
  font-size: 1.3em;
  font-weight: 600;
  color: #333;
}

.character-attr {
  margin: 0 0 4px 0;
  font-size: 0.9em;
  color: #667eea;
  font-weight: 600;
}

.character-attack {
  margin: 0 0 12px 0;
  font-size: 0.85em;
  color: #666;
}

.character-roles {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
}

.role-badge {
  background: #e5e7eb;
  color: #374151;
  padding: 4px 10px;
  border-radius: 12px;
  font-size: 0.75em;
  font-weight: 500;
}
</style>

