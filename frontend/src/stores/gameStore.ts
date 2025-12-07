import {defineStore} from 'pinia'
import {computed, ref} from 'vue'
import * as signalR from '@microsoft/signalr'
import {Dota2Hero, GameDataPackType} from '../types/api'
import {useRoomsStore} from "./roomStore.ts";
import DataApi from "../api/dataApi.ts";

export const useGameStore = defineStore('game', () => {
  const heroes = ref<Dota2Hero[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)
  const connection = ref<signalR.HubConnection | null>(null)
  const isConnected = ref(false)
  const currentRoomId = ref<string | null>(null)

  const charactersByType = computed(() => {
    const grouped: Record<string, Dota2Hero[]> = {}
    heroes.value.forEach(char => {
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

  async function loadHeroes(): Promise<void> {
    try {
      loading.value = true
      error.value = null
      const response = await DataApi.getData(GameDataPackType.DotaHeroes)
      heroes.value = response.data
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
          return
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
        isConnected.value = false
      })

      connection.value.onreconnected(() => {
        isConnected.value = true
        if (currentRoomId.value) {
          connection.value?.invoke('JoinRoom', currentRoomId.value)
        }
      })

      connection.value.onclose(() => {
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
    characters: heroes,
    charactersByType,
    characterTypes,
    loading,
    error,
    isConnected,
    currentRoomId,
    connection,
    loadCharacters: loadHeroes,
    connectToRoom,
    disconnect,
    notifyRoomUpdate
  }
})

