<template>
  <div class="chat-container" :class="{ 'chat-open': isOpen }">
    <button class="chat-toggle" @click="isOpen = !isOpen" :title="isOpen ? 'Close chat' : 'Open chat'">
      <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
        <path d="M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z"></path>
      </svg>
      <span v-if="unreadCount > 0" class="unread-badge">{{ unreadCount }}</span>
    </button>

    <div class="chat-panel">
      <div class="chat-header">
        <h3>Chat</h3>
        <button class="close-btn" @click="isOpen = false">✕</button>
      </div>

      <div class="chat-messages">
        <div
          v-for="message in messages"
          :key="message.id"
          class="message"
        >
          <img v-if="message.avatar" :src="message.avatar" :alt="message.author" class="message-avatar" />
          <div class="message-body">
            <div class="message-author">{{ message.author }}</div>
            <div class="message-content">{{ message.content }}</div>
          </div>
        </div>
      </div>

      <div class="chat-input-container">
        <input
          v-model="newMessage"
          @keyup.enter="sendMessage"
          type="text"
          placeholder="Type a message..."
          class="chat-input"
        />
        <button @click="sendMessage" class="send-btn" :disabled="!newMessage.trim()">
          Send
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'

interface ChatMessage {
  id: string
  author: string
  content: string
  timestamp: Date
  isOwn: boolean
  avatar?: string
}

const isOpen = ref(false)
const newMessage = ref('')
const messages = ref<ChatMessage[]>([
  {
    id: '1',
    author: 'Player 1',
    content: 'Hello everyone!',
    timestamp: new Date(Date.now() - 5 * 60000),
    isOwn: false,
    avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=Player1'
  },
  {
    id: '2',
    author: 'You',
    content: 'Hi there!',
    timestamp: new Date(Date.now() - 3 * 60000),
    isOwn: true,
    avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=You'
  }
])

const unreadCount = computed(() => {
  return !isOpen.value ? messages.value.length : 0
})

function sendMessage(): void {
  if (!newMessage.value.trim()) return

  const message: ChatMessage = {
    id: Date.now().toString(),
    author: 'You',
    content: newMessage.value,
    timestamp: new Date(),
    isOwn: true,
    avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=You'
  }

  messages.value.push(message)
  newMessage.value = ''

  // Scroll to bottom
  setTimeout(() => {
    const messagesContainer = document.querySelector('.chat-messages')
    if (messagesContainer) {
      messagesContainer.scrollTop = messagesContainer.scrollHeight
    }
  }, 0)
}

function formatTime(date: Date): string {
  return date.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit' })
}
</script>

<style scoped>
.chat-container {
  position: fixed;
  right: 0;
  top: 0;
  height: 100vh;
  z-index: 1000;
}

.chat-toggle {
  position: fixed;
  right: 0;
  top: 50%;
  transform: translateY(-50%);
  width: 48px;
  height: 80px;
  border-radius: 8px 0 0 8px;
  background: linear-gradient(90deg, rgba(80, 80, 90, 0.95) 0%, rgba(70, 70, 80, 0.9) 100%);
  border: 1px solid rgba(100, 100, 100, 0.3);
  border-right: none;
  color: white;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  box-shadow: -4px 0 12px rgba(0, 0, 0, 0.4);
  transition: all 0.3s ease;
  z-index: 1001;
}

.chat-toggle:hover {
  background: linear-gradient(90deg, rgba(100, 100, 110, 1) 0%, rgba(90, 90, 100, 0.95) 100%);
  box-shadow: -6px 0 16px rgba(0, 0, 0, 0.6);
}

.unread-badge {
  position: absolute;
  top: -4px;
  right: -4px;
  background: #ff4444;
  color: white;
  border-radius: 50%;
  width: 24px;
  height: 24px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 0.75em;
  font-weight: 700;
}

.chat-panel {
  position: fixed;
  right: 0;
  top: 0;
  width: 300px;
  height: 100vh;
  background: #1a1a1a;
  border-left: 2px solid rgba(64, 64, 64, 0.28);
  display: flex;
  flex-direction: column;
  transform: translateX(100%);
  transition: transform 0.3s ease;
  box-shadow: -4px 0 16px rgba(0, 0, 0, 0.5);
  z-index: 10000;
}

.chat-open .chat-panel {
  transform: translateX(0);
}

.chat-header {
  display: flex;
  justify-content: flex-start;
  align-items: center;
  padding: 16px;
  border-bottom: 1px solid rgba(100, 100, 100, 0.2);
  gap: 12px;
}

.chat-header h3 {
  margin: 0;
  color: #ffffff;
  font-size: 1.1em;
  flex: 1;
}

.close-btn {
  background: none;
  border: none;
  color: rgba(255, 255, 255, 0.6);
  cursor: pointer;
  font-size: 1.2em;
  padding: 4px 8px;
  transition: color 0.3s ease;
}

.close-btn:hover {
  color: #ffffff;
}

.chat-messages {
  flex: 1;
  overflow-y: auto;
  padding: 8px;
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.message {
  display: flex;
  gap: 8px;
  align-items: flex-start;
}

.message-avatar {
  width: 36px;
  height: 36px;
  border-radius: 50%;
  flex-shrink: 0;
  border: 1px solid rgba(100, 100, 100, 0.4);
}

.message-body {
  display: flex;
  flex-direction: column;
  gap: 2px;
  text-align: left;
}

.message-author {
  font-size: 0.8em;
  color: rgba(180, 180, 180, 0.9);
  font-weight: 600;
}

.message-content {
  color: #d0d0d0;
  font-size: 0.85em;
  word-wrap: break-word;
  padding: 4px 8px;
  background: rgba(50, 50, 50, 0.8);
  border-radius: 6px;
  line-height: 1.3;
}

.chat-input-container {
  display: flex;
  gap: 10px;
  padding: 12px;
  border-top: 1px solid rgba(100, 100, 100, 0.2);
  background: rgba(30, 30, 30, 0.5);
}

.chat-input {
  flex: 1;
  padding: 10px 14px;
  background: rgba(50, 50, 50, 0.8);
  border: 1.5px solid rgba(100, 100, 100, 0.4);
  border-radius: 6px;
  color: #d0d0d0;
  font-size: 0.9em;
  transition: all 0.3s ease;
}

.chat-input:focus {
  outline: none;
  border-color: rgba(130, 130, 140, 0.7);
  background: rgba(60, 60, 60, 0.9);
  box-shadow: 0 0 8px rgba(100, 100, 100, 0.2);
}

.chat-input::placeholder {
  color: rgba(150, 150, 150, 0.5);
}

.send-btn {
  padding: 10px 18px;
  background: linear-gradient(135deg, rgba(90, 90, 100, 0.9) 0%, rgba(80, 80, 90, 0.8) 100%);
  border: 1px solid rgba(110, 110, 120, 0.3);
  border-radius: 6px;
  color: #e0e0e0;
  cursor: pointer;
  font-weight: 600;
  font-size: 0.9em;
  transition: all 0.3s ease;
}

.send-btn:hover:not(:disabled) {
  background: linear-gradient(135deg, rgba(110, 110, 120, 1) 0%, rgba(100, 100, 110, 0.95) 100%);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.3);
  transform: translateY(-1px);
}

.send-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

/* Scrollbar styling */
.chat-messages::-webkit-scrollbar {
  width: 6px;
}

.chat-messages::-webkit-scrollbar-track {
  background: rgba(88, 101, 242, 0.1);
}

.chat-messages::-webkit-scrollbar-thumb {
  background: rgba(88, 101, 242, 0.4);
  border-radius: 3px;
}

.chat-messages::-webkit-scrollbar-thumb:hover {
  background: rgba(88, 101, 242, 0.6);
}
</style>
