<template>
  <div class="chat-widget-container">

    <v-scale-transition>
      <v-btn
          v-if="!isOpen"
          color="primary"
          icon="mdi-message-text"
          size="large"
          class="elevation-8"
          @click="isOpen = true"
      ></v-btn>
    </v-scale-transition>

    <v-scale-transition origin="bottom right">
      <v-card
          v-if="isOpen"
          width="380"
          height="550"
          color="surface"
          class="elevation-12 rounded-lg border d-flex flex-column"
      >
        <div class="bg-secondary border-b">
          <div class="d-flex align-center justify-space-between px-2 pt-1">
            <span class="text-caption text-subtitle ml-2">Team Messenger</span>
            <v-btn icon="mdi-chevron-down" variant="text" size="small" color="on-surface" @click="isOpen = false"></v-btn>
          </div>

          <v-tabs
              v-model="activeTab"
              density="compact"
              bg-color="secondary"
              color="primary"
              grow
          >
            <v-tab value="general" class="text-caption">Общая</v-tab>
            <v-tab value="secret" class="text-caption">
              <v-icon start size="small" icon="mdi-lock"></v-icon>
              Секретная
            </v-tab>
          </v-tabs>
        </div>

        <v-window v-model="activeTab" class="flex-grow-1 d-flex flex-column" style="overflow: hidden;">

          <v-window-item value="general" class="fill-height d-flex flex-column">
            <div
                ref="generalContainer"
                class="chat-history pa-4 flex-grow-1"
                style="overflow-y: auto;"
            >
              <MessageList :messages="generalMessages" />
            </div>
          </v-window-item>

          <v-window-item value="secret" class="fill-height d-flex flex-column">
            <template v-if="isSuperUser">
              <div
                  ref="secretContainer"
                  class="chat-history pa-4 flex-grow-1"
                  style="overflow-y: auto;"
              >

                <MessageList :messages="secretMessages" />
              </div>
            </template>

          </v-window-item>
        </v-window>

        <v-divider color="border"></v-divider>
        <v-card-actions
            class="pa-3 bg-surface-darken-1"
            v-if="activeTab === 'general' || (activeTab === 'secret' && isSuperUser)"
        >
          <v-text-field
              v-model="currentContent"
              variant="outlined"
              density="compact"
              hide-details
              bg-color="background-darken-1"
              color="primary"
              :placeholder="activeTab === 'secret' ? 'Шифрованное сообщение...' : 'Написать всем...'"
              @keyup.enter="sendMessage"
          >
            <template v-slot:append-inner>
              <v-icon color="primary" class="cursor-pointer" @click="sendMessage">
                mdi-send
              </v-icon>
            </template>
          </v-text-field>
        </v-card-actions>
      </v-card>
    </v-scale-transition>
  </div>
</template>

<script setup lang="ts">
import {ref, nextTick, watch, computed} from 'vue';
import {useGameViewModel} from "../viewModels/gameViewModel.js";
import {useGameStore} from "../stores/gameStore.js";

const viewModel = useGameViewModel();
const gameStore = useGameStore();

// TODO: используй их
const generalMessages = computed(() => viewModel.chatGeneralMessages);
const spyMessages = computed(() => viewModel.chatSpyMessages);

// --- Состояние Виджета ---
const isOpen = ref(false);       // Открыт ли чат
const activeTab = ref('general');// Текущая вкладка
const isSuperUser = ref(false);  // ПРАВА ДОСТУПА (false по умолчанию)

// --- Ссылки на DOM элементы для скролла ---
const generalContainer = ref(null);
const secretContainer = ref(null);

// --- Ввод текста ---
const currentContent = ref('');

async function sendMessage() {
  const content = currentContent.value;
  if (!messageValid(content)) return;

  const isSpyMessage = activeTab.value === 'general';
  await gameStore.addChatMessage(content, isSpyMessage);

  currentContent.value = '';
  await nextTick();
  scrollToBottom();
}

function messageValid(content: string){
  // TODO: length etc..
  return true;
}


// --- Логика скролла ---
const scrollToBottom = () => {
  const container = activeTab.value === 'general' ? generalContainer.value : secretContainer.value;
  // Проверяем существование контейнера (может быть null, если вкладка скрыта/нет прав)
  if (container) {
    container.scrollTop = container.scrollHeight;
  }
};

// Следим за переключением вкладок, чтобы прокрутить вниз при открытии
watch(activeTab, async () => {
  await nextTick();
  scrollToBottom();
});

// Следим за открытием виджета
watch(isOpen, async (val) => {
  if (val) {
    await nextTick();
    scrollToBottom();
  }
});
</script>

<script>
// --- Подкомпонент для рендеринга списка сообщений ---
// (Вынесен в этот же файл для удобства копирования "Standalone")
import { h } from 'vue';
import { VAvatar, VImg } from 'vuetify/components';

const MessageList = (props) => {
  if (!props.messages.length) {
    return h('div', { class: 'text-center mt-10 text-subtitle' }, 'История пуста');
  }

  return props.messages.map(msg => {
    return h('div', {
      key: msg.id,
      class: ['d-flex mb-4 align-start', msg.isMe ? 'flex-row-reverse' : '']
    }, [
      h(VAvatar, { size: 40, class: 'elevation-2 border', style: 'border-color: #4a4a4a !important;' }, () => [
        h(VImg, { src: msg.avatar })
      ]),
      h('div', {
        class: [
          'mx-3 pa-3 rounded-lg elevation-1',
          msg.isMe ? 'bg-primary text-on-primary' : 'bg-secondary text-on-secondary'
        ],
        style: 'max-width: 75%; min-width: 100px;'
      }, [
        h('div', {
          class: ['text-caption font-weight-bold mb-1', msg.isMe ? 'text-white' : 'text-primary']
        }, msg.nickname),
        h('div', { class: 'text-body-2' }, msg.text)
      ])
    ]);
  });
};
</script>

<style scoped>
/* Фиксируем виджет в правом нижнем углу */
.chat-widget-container {
  position: fixed;
  bottom: 20px;
  right: 20px;
  z-index: 9999;
  display: flex;
  flex-direction: column;
  align-items: flex-end;
}

/* Скроллбар */
.chat-history::-webkit-scrollbar {
  width: 6px;
}
.chat-history::-webkit-scrollbar-track {
  background: #1a1a1a;
}
.chat-history::-webkit-scrollbar-thumb {
  background-color: #4a4a4a;
  border-radius: 3px;
}
.cursor-pointer {
  cursor: pointer;
}
</style>