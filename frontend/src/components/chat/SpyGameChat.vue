<template>
  <div class="chat-wrapper" :class="{ 'is-closed': !isOpen }">
    <v-badge
        v-if="!isOpen"
        :model-value="totalUnread > 0"
        :content="totalUnread > 99 ? '99+' : totalUnread"
        color="error"
        location="top end"
        offset-x="-2"
        offset-y="-2"
        bordered
        overlap
    >
      <v-btn
          class="chat-trigger"
          color="primary"
          icon="mdi-chat-processing"
          size="large"
          elevation="8"
          @click="isOpen = true"
      />
    </v-badge>

    <div v-else class="messenger-container">
      <div class="messenger-header" @click="isOpen = false">
        <v-icon icon="mdi-chat-processing" size="20" color="title" />
        <div class="header-icon">
          <v-icon
              icon="mdi-chevron-down"
              size="20"
              color="title"
          />
        </div>
      </div>

      <div class="messenger-tabs">
        <div
            class="tab-item"
            :class="{ active: activeTab === 'general' }"
            @click="activeTab = 'general'"
        >
          {{$t('chat.general')}}
        </div>

        <div
            v-if="viewModel.me.isSpy && viewModel.settings.spiesCount > 1"
            class="tab-item"
            :class="{ active: activeTab === 'secret' }"
            @click="activeTab = 'secret'"
        >
          <span class="lock-icon"></span>
          {{$t('chat.secret')}}
        </div>
      </div>

      <div class="messages-area">
        <!-- Общая -->
        <div
            v-show="activeTab === 'general'"
            ref="generalContainer"
            class="messages-viewport"
        >
          <div
              v-for="(msg, index) in generalMessages"
              :key="'g-' + index"
              class="message-row"
              :class="{ 'is-me': msg.userId === viewModel.me.userId }"
          >
            <v-avatar size="32" class="mt-1 flex-shrink-0">
              <v-img :src="msg.avatarUrl" alt="Avatar">
                <template #placeholder>
                  <v-icon color="grey-darken-1">
                    mdi-account-circle
                  </v-icon>
                </template>
              </v-img>
            </v-avatar>

            <div class="message-wrapper">
              <div class="username-label">
                {{ msg.username }}
              </div>
              <div class="message-bubble">
                {{ msg.content }}
              </div>
            </div>
          </div>
        </div>

        <!-- Секретная -->
        <div
            v-if="canShowSecret"
            v-show="activeTab === 'secret'"
            ref="secretContainer"
            class="messages-viewport"
        >
          <div
              v-for="(msg, index) in secretMessages"
              :key="'s-' + index"
              class="message-row"
              :class="{ 'is-me': msg.userId === viewModel.me.userId }"
          >
            <v-avatar size="32" class="mt-1 flex-shrink-0">
              <v-img :src="msg.avatarUrl" alt="Avatar">
                <template #placeholder>
                  <v-icon color="grey-darken-1">
                    mdi-account-circle
                  </v-icon>
                </template>
              </v-img>
            </v-avatar>

            <div class="message-wrapper">
              <div class="username-label">
                {{ msg.username }}
              </div>
              <div class="message-bubble">
                {{ msg.content }}
              </div>
            </div>
          </div>
        </div>
      </div>

      <div class="messenger-footer">
        <v-text-field
            class="msg-input"
            v-model="currentContent"
            :placeholder="activeTab === 'general'
                        ? $t('chat.messageEveryonePlaceholder')
                        : $t('chat.sendSecretPlaceholder')"
            id="chatMessageInput"
            :aria-label="activeTab === 'general' ? 'messageEveryoneAria' : 'sendSecretAria'"
            density="comfortable"
            variant="outlined"
            color="primary"
            bg-color="surface-darken-1"
            :maxlength="MAX_MESSAGE_LENGTH"
            :counter="MAX_MESSAGE_LENGTH"
            hide-details="auto"
            @keyup.enter="handleSend"
        >
          <template #append-inner>
            <v-btn
                icon="mdi-send"
                variant="text"
                color="primary"
                density="comfortable"
                :disabled="!currentContent || currentContent.length > MAX_MESSAGE_LENGTH"
                @click="handleSend"
            />
          </template>
        </v-text-field>

      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, nextTick, watch, onMounted, onBeforeUnmount } from 'vue'
import { useGameViewModel } from '../../viewModels/gameViewModel.js'
import { useGameStore } from '../../stores/gameStore.js'

const MAX_MESSAGE_LENGTH = 300

const viewModel = useGameViewModel()
const gameStore = useGameStore()

const isOpen = ref(false)
const activeTab = ref('general')
const currentContent = ref('')

// Разрешение секретной вкладки
const canShowSecret = computed(() => !!(viewModel?.me?.isSpy && viewModel?.settings?.spiesCount > 1))

// Контейнеры прокрутки
const generalContainer = ref(null)
const secretContainer = ref(null)

const generalMessages = computed(() => viewModel.chatGeneralMessages)
const secretMessages = computed(() => viewModel.chatSpyMessages)

// Локальное состояние «рядом с низом» по вкладкам
const isNearBottom = ref({ general: true, secret: true })


const unreadGeneral = ref(0)
const unreadSecret = ref(0)
const totalUnread = computed(() => unreadGeneral.value + unreadSecret.value)

const prevGeneralLen = ref(0)
const prevSecretLen = ref(0)

function computeIsNearBottom(el, threshold = 16) {
  if (!el) return true
  const distance = el.scrollHeight - (el.scrollTop + el.clientHeight)
  return distance <= threshold
}

function updateNearBottom(tab) {
  const el = tab === 'general' ? generalContainer.value : secretContainer.value
  if (!el) return
  isNearBottom.value[tab] = computeIsNearBottom(el)

  if (isOpen.value && activeTab.value === tab && isNearBottom.value[tab]) {
    if (tab === 'general') unreadGeneral.value = 0
    else unreadSecret.value = 0
  }
}

function onGenScroll() { updateNearBottom('general') }
function onSecScroll() { updateNearBottom('secret') }

async function handleSend() {
  const content = (currentContent.value || '').toString().trim()

  if (!content) return
  if (content.length > MAX_MESSAGE_LENGTH) return

  await gameStore.addChatMessage(content, activeTab.value === 'secret')
  currentContent.value = ''
  await nextTick()
  scrollToBottom(activeTab.value)
}

function scrollToBottom(tab) {
  const el = tab === 'general' ? generalContainer.value : secretContainer.value
  if (el) el.scrollTop = el.scrollHeight
}

// Скролл при открытии/переключении вкладок — только если у низа
watch([isOpen, activeTab], async () => {
  await nextTick()
  const tab = activeTab.value
  if (isNearBottom.value[tab]) scrollToBottom(tab)

  if (isOpen.value && isNearBottom.value[tab]) {
    if (tab === 'general') unreadGeneral.value = 0
    else unreadSecret.value = 0
  }
})

function shouldCountUnread(tab) {

  if (!isOpen.value) return true
  if (activeTab.value !== tab) return true
  return !isNearBottom.value[tab]
}


watch(() => generalMessages.value?.length, async () => {
  const el = generalContainer.value
  const newLen = generalMessages.value?.length || 0
  const inc = Math.max(0, newLen - (prevGeneralLen.value || 0))
  const prev = el ? el.scrollHeight : 0
  await nextTick()

  if (el) {
    if (isOpen.value && isNearBottom.value.general) {
      scrollToBottom('general')
    } else if (isOpen.value) {
      const delta = el.scrollHeight - prev
      if (delta > 0) el.scrollTop = el.scrollTop + delta
    }
  }

  if (inc > 0 && shouldCountUnread('general')) {
    unreadGeneral.value += inc
  }
  prevGeneralLen.value = newLen
})

watch(() => secretMessages.value?.length, async () => {
  const el = secretContainer.value
  const newLen = secretMessages.value?.length || 0
  const inc = Math.max(0, newLen - (prevSecretLen.value || 0))
  const prev = el ? el.scrollHeight : 0
  await nextTick()

  if (el) {
    if (isOpen.value && isNearBottom.value.secret) {
      scrollToBottom('secret')
    } else if (isOpen.value) {
      const delta = el.scrollHeight - prev
      if (delta > 0) el.scrollTop = el.scrollTop + delta
    }
  }

  if (inc > 0 && shouldCountUnread('secret')) {
    unreadSecret.value += inc
  }
  prevSecretLen.value = newLen
})

onMounted(() => {
  if (generalContainer.value) generalContainer.value.addEventListener('scroll', onGenScroll)
  if (secretContainer.value) secretContainer.value.addEventListener('scroll', onSecScroll)
  // Инициализируем предыдущие длины при первом монтировании
  prevGeneralLen.value = generalMessages.value?.length || 0
  prevSecretLen.value = secretMessages.value?.length || 0
})

onBeforeUnmount(() => {
  if (generalContainer.value) generalContainer.value.removeEventListener('scroll', onGenScroll)
  if (secretContainer.value) secretContainer.value.removeEventListener('scroll', onSecScroll)
})
</script>

<style scoped>
.chat-wrapper {
  position: fixed;
  bottom: 20px;
  right: 20px;
  z-index: 9999;
  display: flex;
  flex-direction: column;
  align-items: flex-end;
}

.chat-trigger {
  width: 56px;
  height: 56px;
  border-radius: 50%;
  background-color: rgb(var(--v-theme-primary));
  cursor: pointer;
  box-shadow: 0 4px 12px rgba(0,0,0,0.3);
  display: flex;
  align-items: center;
  justify-content: center;
  transition: transform 0.2s cubic-bezier(0.175, 0.885, 0.32, 1.275);
}

.chat-trigger:hover {
  transform: scale(1.1);
}

.messenger-container {
  width: clamp(320px, 24vw, 420px);
  height: min(65vh, 620px);
  background-color: rgb(var(--v-theme-surface));
  border-radius: 12px;
  display: flex;
  flex-direction: column;
  box-shadow: 0 8px 24px rgba(0,0,0,0.4);
  overflow: hidden;
  animation: slideUp 0.3s ease-out;
}

.messenger-header {
  padding: 5px 10px;
  display: flex;
  justify-content: space-between;
  align-items: center;
  cursor: pointer;
}

.messenger-header:hover {
  background-color: color-mix(in srgb, currentColor 12%, transparent);
}

.messenger-tabs {
  display: flex;
  border-bottom: 2px solid rgb(var(--v-theme-border));
}

.tab-item {
  flex: 1;
  padding: 12px;
  text-align: center;
  cursor: pointer;
  font-size: 0.85rem;
  border-bottom: 2px solid transparent;
}

.tab-item.active {
  color: rgb(var(--v-theme-primary));
  border-bottom: 2px solid rgb(var(--v-theme-primary));
}

.messages-area {
  display: contents;
}

.messages-viewport {
  flex: 1 1 auto;
  min-height: 0;
  background-color: rgb(var(--v-theme-background-darken-1));
  overflow-y: auto;
  padding: 12px;
}

.messenger-footer {
  padding: 12px;
}

.lock-icon {
  font-size: 0.8rem;
  margin-right: 4px;
}

.message-row {
  display: flex;
  gap: 12px;
  max-width: 100%;
}

.message-row.is-me {
  flex-direction: row-reverse;
}

.message-wrapper {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.username-label {
  font-size: 12px;
  font-weight: 600;
  /* Прижимаем лейбл к краю сообщения */
  margin: 2px;
  align-self: flex-start;
  text-align: left;
}

.message-bubble {
  padding: 8px 14px;
  background-color: rgb(var(--v-theme-surface));
  border-radius: 4px 12px 12px 12px;
  font-size: 14px;
  line-height: 1.4;

  max-width: 100%;
  white-space: pre-wrap;
  word-break: break-word;
  overflow-wrap: anywhere;
}

.is-me .message-bubble {
  background-color: rgb(var(--v-theme-primary));
  border-radius: 12px 4px 12px 12px;
  color: white;
}

/* Для своих сообщений прижимаем имя к правому краю */
.is-me .username-label {
  align-self: flex-end;
  text-align: right;
}

.messages-viewport::-webkit-scrollbar {
  width: 6px;
}

.messages-viewport::-webkit-scrollbar-thumb {
  background: rgb(var(--v-theme-border));
  border-radius: 10px;
}
</style>
