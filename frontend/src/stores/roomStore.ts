import { defineStore } from 'pinia'
import { ref } from 'vue'
import type {
  CreateRoomRequest,
  CreateRoomResponse,
  JoinRoomRequest,
  JoinRoomResponse,
  RoomResponse,
  StartGameRequest
} from '../types/api'
import api from '../plugins/axiosConfig'

export const useRoomsStore = defineStore('rooms', () => {
  const currentRoom = ref<RoomResponse | null>(null)
  const loading = ref(false)
  const error = ref<string | null>(null)

  async function createRoom(): Promise<CreateRoomResponse> {
    try {
      loading.value = true
      error.value = null
      const request: CreateRoomRequest = {}
      const response = await api.post<CreateRoomResponse>('/rooms/create', request)
      return response.data
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to create room'
      throw err
    } finally {
      loading.value = false
    }
  }

  async function joinRoom(shortCode: string | null = null, roomId: string | null = null): Promise<JoinRoomResponse> {
    try {
      loading.value = true
      error.value = null
      const request: JoinRoomRequest = { shortCode, roomId }
      const response = await api.post<JoinRoomResponse>('/rooms/join', request)
      return response.data
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to join room'
      throw err
    } finally {
      loading.value = false
    }
  }

  async function fetchRoom(roomId: string): Promise<RoomResponse> {
    try {
      loading.value = true
      error.value = null
      const response = await api.get<RoomResponse>(`/rooms/${roomId}`)
      currentRoom.value = response.data
      return response.data
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to fetch room'
      throw err
    } finally {
      loading.value = false
    }
  }

  async function startGame(roomId: string, location: string | null = null): Promise<void> {
    try {
      loading.value = true
      error.value = null
      const request: StartGameRequest = { location }
      await api.post(`/rooms/${roomId}/start`, request)
      await fetchRoom(roomId)
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to start game'
      throw err
    } finally {
      loading.value = false
    }
  }

  async function leaveRoom(roomId: string): Promise<void> {
    try {
      loading.value = true
      error.value = null
      await api.post(`/rooms/${roomId}/leave`)
      currentRoom.value = null
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to leave room'
      throw err
    } finally {
      loading.value = false
    }
  }

  function clearRoom(): void {
    currentRoom.value = null
    error.value = null
  }

  return {
    currentRoom,
    loading,
    error,
    createRoom,
    joinRoom,
    fetchRoom,
    startGame,
    leaveRoom,
    clearRoom
  }
})

