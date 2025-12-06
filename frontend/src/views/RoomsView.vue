<template>
  <div class="rooms-container">
    <header class="header">
      <div class="user-info">
        <img v-if="authStore.user?.avatarUrl" :src="authStore.user.avatarUrl" :alt="authStore.user.username" class="avatar" />
        <span>{{ authStore.user?.username }}</span>
        <button @click="handleLogout" class="logout-btn">Logout</button>
      </div>
    </header>

    <main class="main-content">
      <h1>Game Rooms</h1>

      <div class="actions">
        <div class="create-room">
          <button @click="showCreateModal = true" class="btn-primary">
            ➕ Create Room
          </button>
        </div>

        <div class="join-room">
          <input 
            v-model="joinCode" 
            @keyup.enter="handleJoin"
            placeholder="Enter room code" 
            class="code-input"
            maxlength="6"
            style="text-transform: uppercase;"
          />
          <button @click="handleJoin" class="btn-secondary" :disabled="!joinCode || roomsStore.loading">
            Join
          </button>
        </div>
      </div>

      <div v-if="roomsStore.error" class="error-message">
        {{ roomsStore.error }}
      </div>

      <!-- Create Room Modal -->
      <div v-if="showCreateModal" class="modal-overlay" @click="showCreateModal = false">
        <div class="modal" @click.stop>
          <h2>Create New Room</h2>
          <input 
            v-model="newRoomLocation" 
            placeholder="Location (optional)" 
            class="input"
          />
          <div class="modal-actions">
            <button @click="handleCreateRoom" class="btn-primary" :disabled="roomsStore.loading">
              Create
            </button>
            <button @click="showCreateModal = false" class="btn-secondary">Cancel</button>
          </div>
        </div>
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/authStore.ts'
import { useRoomsStore } from '../stores/roomStore.ts'

const router = useRouter()
const authStore = useAuthStore()
const roomsStore = useRoomsStore()

const showCreateModal = ref(false)
const newRoomLocation = ref('')
const joinCode = ref('')

async function handleCreateRoom(): Promise<void> {
  try {
    const response = await roomsStore.createRoom(newRoomLocation.value || null)
    showCreateModal.value = false
    newRoomLocation.value = ''
    router.push(`/room/${response.roomId}`)
  } catch (error) {
    console.error('Failed to create room:', error)
  }
}

async function handleJoin(): Promise<void> {
  if (!joinCode.value) return
  
  try {
    const response = await roomsStore.joinRoom(joinCode.value.toUpperCase(), null)
    joinCode.value = ''
    router.push(`/room/${response.roomId}`)
  } catch (error) {
    console.error('Failed to join room:', error)
  }
}

function handleLogout(): void {
  authStore.logout()
}
</script>

<style scoped>
.rooms-container {
  min-height: 100vh;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 20px;
}

.header {
  max-width: 1200px;
  margin: 0 auto 32px;
  background: white;
  padding: 16px 24px;
  border-radius: 12px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.user-info {
  display: flex;
  align-items: center;
  gap: 12px;
  justify-content: space-between;
}

.avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
}

.logout-btn {
  background: #ef4444;
  color: white;
  border: none;
  padding: 8px 16px;
  border-radius: 6px;
  cursor: pointer;
  font-size: 0.9em;
}

.logout-btn:hover {
  background: #dc2626;
}

.main-content {
  max-width: 1200px;
  margin: 0 auto;
  background: white;
  padding: 32px;
  border-radius: 12px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

h1 {
  margin: 0 0 32px 0;
  color: #333;
  text-align: center;
}

.actions {
  display: flex;
  gap: 16px;
  margin-bottom: 24px;
  flex-wrap: wrap;
}

.create-room,
.join-room {
  flex: 1;
  min-width: 200px;
}

.join-room {
  display: flex;
  gap: 8px;
}

.code-input {
  flex: 1;
  padding: 12px;
  border: 2px solid #e5e7eb;
  border-radius: 8px;
  font-size: 1.1em;
  text-align: center;
  letter-spacing: 4px;
  font-weight: 600;
}

.code-input:focus {
  outline: none;
  border-color: #667eea;
}

.btn-primary {
  background: #667eea;
  color: white;
  border: none;
  padding: 12px 24px;
  border-radius: 8px;
  cursor: pointer;
  font-size: 1em;
  font-weight: 600;
  width: 100%;
  transition: background 0.2s;
}

.btn-primary:hover:not(:disabled) {
  background: #5568d3;
}

.btn-primary:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.btn-secondary {
  background: #6b7280;
  color: white;
  border: none;
  padding: 12px 24px;
  border-radius: 8px;
  cursor: pointer;
  font-size: 1em;
  font-weight: 600;
  white-space: nowrap;
  transition: background 0.2s;
}

.btn-secondary:hover:not(:disabled) {
  background: #4b5563;
}

.btn-secondary:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.error-message {
  background: #fee2e2;
  color: #991b1b;
  padding: 12px;
  border-radius: 8px;
  margin-bottom: 16px;
}

.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
}

.modal {
  background: white;
  padding: 32px;
  border-radius: 12px;
  max-width: 400px;
  width: 90%;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3);
}

.modal h2 {
  margin: 0 0 24px 0;
  color: #333;
}

.input {
  width: 100%;
  padding: 12px;
  border: 2px solid #e5e7eb;
  border-radius: 8px;
  font-size: 1em;
  margin-bottom: 24px;
  box-sizing: border-box;
}

.input:focus {
  outline: none;
  border-color: #667eea;
}

.modal-actions {
  display: flex;
  gap: 12px;
}

.modal-actions .btn-primary,
.modal-actions .btn-secondary {
  flex: 1;
}
</style>
