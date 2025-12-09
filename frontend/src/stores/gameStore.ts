import {defineStore} from 'pinia'
import {computed, ref} from 'vue'
import * as signalR from '@microsoft/signalr'
import {GameRoom} from "../types/game/gameRoom.ts";
import GameApi from "../api/gameApi.ts";
import {useAuthStore} from "./authStore.ts";

export const useGameStore = defineStore('game', () => {
    const hubUrl = '/hubs/game'

    const gameRoom = ref<GameRoom>()

    const loading = ref(false)
    const error = ref<string | null>(null)
    const connection = ref<signalR.HubConnection | null>(null)
    const isConnected = ref(false)

    const currentPlayer = computed(() => {
        const authStore = useAuthStore();
        if (!authStore.user) {
            return undefined;
        }

        return gameRoom.value?.players.find(p => p.userId === authStore.user!.discordId)!
    })

    async function callExternalOperation<T>(action: () => Promise<T>): Promise<T | null> {
        loading.value = true;
        error.value = null
        try {
            return await action();
        } catch (err: any) {
            error.value = err.response?.data?.message
            throw err
        } finally {
            loading.value = false;
        }
    }

    async function connectToRoom(): Promise<void> {
        connection.value = new signalR.HubConnectionBuilder()
            .withUrl(hubUrl, {
                withCredentials: true
            })
            .withAutomaticReconnect()
            .build()

        connection.value.on('GameChangedNotify', (game: GameRoom) => {
            updateGameRoom(game)
        })

        connection.value.on('ExpectedError', (message: string) => {
            error.value = message
            console.error(message)
        })

        connection.value.onreconnecting(() => {
            isConnected.value = false
        })

        connection.value.onreconnected(async () => {
            isConnected.value = true

            const roomId = gameRoom.value?.id;

            connection.value!.invoke<GameRoom>('JoinRoom', null, roomId)
        })

        connection.value.onclose(() => {
            isConnected.value = false
            updateGameRoom(undefined)
        })

        await connection.value.start()
        isConnected.value = true
    }

    function updateGameRoom(room?: GameRoom): void {
        gameRoom.value = room
    }

    async function createRoom() {
        await callExternalOperation(async (): Promise<void> => {
            const response = await GameApi.create()
            updateGameRoom(response.data)
        });
    }

    async function joinRoom(shortCode: string | null = null, roomId: string | null = null) {
        await callExternalOperation(async (): Promise<void> => {
            await connectToRoom();
            await connection.value!.invoke('JoinRoom', shortCode, roomId)
        });
    }

    async function leaveRoom(): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('LeaveRoom', gameRoom.value!.id)
        });
    }

    async function startGame(): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('StartGame', gameRoom.value!.id)
        });
    }

    return {
        loading,
        error,
        gameRoom,
        currentPlayer,
        isConnected,
        createRoom,
        joinRoom,
        leaveRoom,
        startGame,
    }
})

