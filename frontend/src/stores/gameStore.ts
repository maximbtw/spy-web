import {defineStore} from 'pinia'
import {computed, ref} from 'vue'
import * as signalR from '@microsoft/signalr'
import {GameRoom} from "../types/game/gameRoom.ts";
import GameApi from "../api/gameApi.ts";
import {CreateRoomRequest} from "../types/api.ts";
import {useDataPuckStore} from "./dataPuckStore.ts";
import {GameDataPack} from "../types/game/gameDataPack.ts";
import {GameDataPuckItemState} from "../types/game/gameDataPuckItemState.ts";
import router from "../router";

export const useGameStore = defineStore('game', () => {
    const hubUrl = '/hubs/game'

    const dataPuckStore = useDataPuckStore()

    const gameRoom = ref<GameRoom>()

    const loading = ref(false)
    const error = ref<string | null>(null)
    const connection = ref<signalR.HubConnection | null>(null)
    const isConnected = ref(false)

    const isLoading = computed(() => loading.value || dataPuckStore.loading)

    async function callExternalOperation<T>(action: () => Promise<T>, withLoading: boolean = true): Promise<T | null> {
        if(withLoading){
            loading.value = true;
        }
        error.value = null
        try {
            return await action();
        } catch (err: any) {
            error.value = err.response?.data?.message
            throw err
        } finally {
            if(withLoading){
                loading.value = false;
            }
        }
    }

    async function connectToRoom(): Promise<void> {
        connection.value = new signalR.HubConnectionBuilder()
            .withUrl(hubUrl, {
                withCredentials: true
            })
            .withAutomaticReconnect()
            .build()

        connection.value.on("ForceDisconnect", async () => {
            if(connection.value){
                await connection.value.stop();
            }
        });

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

            await connection.value!.invoke<GameRoom>('JoinRoom', null, roomId)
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

    async function createRoom(request: CreateRoomRequest) {
        await callExternalOperation(async (): Promise<void> => {
            const response = await GameApi.create(request)
            updateGameRoom(response.data)
        });
    }

    async function joinRoom(shortCode: string | null = null, roomId: string | null = null) {
        await callExternalOperation(async (): Promise<void> => {
            await connectToRoom();
            await connection.value!.invoke('JoinRoom', shortCode, roomId)

            if(gameRoom.value){
                if(gameRoom.value.settings.dataPuck == GameDataPack.DotaHeroes){
                    await dataPuckStore.loadDota2Heroes()
                }
                await router.push(`/room/${gameRoom.value.id}`)
            }
        });
    }

    async function leaveRoom(): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('LeaveRoom', gameRoom.value!.id)
            await router.push('/rooms')
        }, false);
    }

    async function startRound(): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('StartRound', gameRoom.value!.id)
        }, false);
    }

    async function startVoting(targetUserId: string): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('StartVoting', gameRoom.value!.id, targetUserId)
        }, false);
    }

    async function vote(agreeWithVote: boolean): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('Vote', gameRoom.value!.id, agreeWithVote)
        }, false);
    }

    async function selectTarget(targetId: number): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('SelectTarget', gameRoom.value!.id, targetId)
        }, false);
    }

    async function setDataPuckItemState(targetId: number, state: GameDataPuckItemState): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('SetDataPuckItemState', gameRoom.value!.id, targetId, state)
        }, false);
    }

    async function resetDataPuckItemStates(): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('ResetDataPuckItemStates', gameRoom.value!.id)
        }, false);
    }

    return {
        isLoading,
        error,
        gameRoom,
        isConnected,
        createRoom,
        joinRoom,
        leaveRoom,
        startRound,
        startVoting,
        vote,
        selectTarget,
        setDataPuckItemState,
        resetDataPuckItemStates
    }
})

