import {defineStore} from 'pinia'
import {ref} from 'vue'
import * as signalR from '@microsoft/signalr'
import {GameRoom} from "../types/game/gameRoom.ts";
import GameApi from "../api/gameApi.ts";

export const useGameStore = defineStore('game', () => {
    const hubUrl = '/hubs/game'

    const gameRoom = ref<GameRoom>()

    const loading = ref(false)
    const error = ref<string | null>(null)
    const connection = ref<signalR.HubConnection | null>(null)
    const isConnected = ref(false)

    function updateGameRoom(room?: GameRoom): void {
        gameRoom.value = room
    }

    async function createRoom() {
        try {
            loading.value = true
            error.value = null
            const response = await GameApi.create()
            const gameStore = useGameStore()
            gameStore.updateGameRoom(response.data)
        } catch (err: any) {
            error.value = err.response?.data?.message || 'Failed to create room'
            throw err
        } finally {
            loading.value = false
        }
    }

    async function joinRoom(shortCode: string | null = null, roomId: string | null = null) {
        await connectToRoom();

        const gameRoom: GameRoom = await connection.value!.invoke<GameRoom>('JoinRoom', {shortCode, roomId})

        updateGameRoom(gameRoom)
    }

    async function leaveRoom(): Promise<void> {
        const gameStore = useGameStore()

        await gameStore.connection!.invoke('LeaveRoom', gameStore.gameRoom?.id)

        gameStore.updateGameRoom(undefined)
    }

    async function connectToRoom(): Promise<void> {
        try {
            connection.value = new signalR.HubConnectionBuilder()
                .withUrl(hubUrl, {
                    withCredentials: true
                })
                .withAutomaticReconnect()
                .build()

            connection.value.on('PlayerJoined', (game: GameRoom) => {
                updateGameRoom(game)
            })

            connection.value.on('PlayerLeft', (game: GameRoom) => {
                updateGameRoom(game)
            })

            connection.value.on('UpdateState', (game: GameRoom) => {
                updateGameRoom(game)
            })

            connection.value.onreconnecting(() => {
                isConnected.value = false
            })

            connection.value.onreconnected(async () => {
                isConnected.value = true

                const roomId = gameRoom.value?.id;

                const room : GameRoom = await connection.value!.invoke<GameRoom>('JoinRoom', {roomId: roomId})
                updateGameRoom(room)
            })

            connection.value.onclose(() => {
                isConnected.value = false
            })

            await connection.value.start()
            isConnected.value = true

        } catch (err) {
            console.error('Failed to connect to SignalR:', err)
            error.value = 'Failed to connect to game hub'
            isConnected.value = false
        }
    }

    return {
        loading,
        error,
        gameRoom,
        isConnected,
        connection,
        createRoom,
        joinRoom,
        leaveRoom,
        updateGameRoom
    }
})

