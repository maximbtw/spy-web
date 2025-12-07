import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import * as signalR from '@microsoft/signalr'
import type { Character } from '../types/api'
import api from '../plugins/axiosConfig'
import {useRoomsStore} from "./roomStore.ts";

export const useGameStore = defineStore('game', () => {
  const characters = ref<Character[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)
  const connection = ref<signalR.HubConnection | null>(null)
  const isConnected = ref(false)
  const currentRoomId = ref<string | null>(null)

  // Группировка персонажей по primary_attr
  const charactersByType = computed(() => {
    const grouped: Record<string, Character[]> = {}
    characters.value.forEach(char => {
      const attr = char.primary_attr
      if (!grouped[attr]) {
        grouped[attr] = []
      }
      grouped[attr].push(char)
    })
    return grouped
  })

  // Получение всех типов (primary_attr)
  const characterTypes = computed(() => {
    return Object.keys(charactersByType.value).sort()
  })

  async function loadCharacters(): Promise<void> {
    try {
      loading.value = true
      error.value = null
      const response = await api.get<Character[]>('/data/get-data')
      characters.value = response.data
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to load characters'
      console.error('Failed to load characters:', err)
    } finally {
      loading.value = false
    }
  }

  async function connectToRoom(roomId: string): Promise<void> {
    try {
      if (connection.value && connection.value.state === signalR.HubConnectionState.Connected) {
        if (currentRoomId.value === roomId) {
          return // Уже подключены к этой комнате
        }
        await disconnect()
      }

      const hubUrl = '/hubs/game'
      connection.value = new signalR.HubConnectionBuilder()
        .withUrl(hubUrl, {
          withCredentials: true
        })
        .withAutomaticReconnect()
        .build()

      // Обработчики событий
      connection.value.on('PlayerJoined', (roomId: string) => {
          const roomsStore = useRoomsStore()
          roomsStore.fetchRoom(roomId)
      })

      connection.value.on('PlayerLeft', (roomId: string) => {
          const roomsStore = useRoomsStore()
          roomsStore.fetchRoom(roomId)
      })

      connection.value.on('RoomUpdated', (roomId: string) => {
          const roomsStore = useRoomsStore()
          roomsStore.fetchRoom(roomId)
      })

      connection.value.onreconnecting(() => {
        console.log('SignalR reconnecting...')
        isConnected.value = false
      })

      connection.value.onreconnected(() => {
        console.log('SignalR reconnected')
        isConnected.value = true
        if (currentRoomId.value) {
          connection.value?.invoke('JoinRoom', currentRoomId.value)
        }
      })

      connection.value.onclose(() => {
        console.log('SignalR connection closed')
        isConnected.value = false
      })

      await connection.value.start()
      isConnected.value = true
      currentRoomId.value = roomId

      await connection.value.invoke('JoinRoom', roomId)
    } catch (err) {
      console.error('Failed to connect to SignalR:', err)
      error.value = 'Failed to connect to game hub'
      isConnected.value = false
    }
  }

  async function disconnect(): Promise<void> {
    if (connection.value) {
      if (currentRoomId.value) {
        await connection.value.invoke('LeaveRoom', currentRoomId.value)
      }
      await connection.value.stop()
      connection.value = null
      isConnected.value = false
      currentRoomId.value = null
    }
  }

  async function notifyRoomUpdate(roomId: string): Promise<void> {
    if (connection.value && isConnected.value) {
      try {
        await connection.value.invoke('NotifyRoomUpdate', roomId)
      } catch (err) {
        console.error('Failed to notify room update:', err)
      }
    }
  }

  return {
    characters,
    charactersByType,
    characterTypes,
    loading,
    error,
    isConnected,
    currentRoomId,
    connection,
    loadCharacters,
    connectToRoom,
    disconnect,
    notifyRoomUpdate
  }
})

