import {defineStore} from 'pinia'
import {ref} from 'vue'
import * as signalR from '@microsoft/signalr'
import {Game} from "../types/game/game.ts";
import GameApi from "../api/gameApi.ts";
import {CreateGameRequest} from "../types/api.ts";
import {useDataPuckStore} from "./dataPuckStore.ts";
import {GameDataPack} from "../types/game/gameDataPack.ts";
import {GameDataPuckItemState} from "../types/game/gameDataPuckItemState.ts";
import router from "../config/router.ts";
import {useNotificationStore} from "./notificationStore.ts";
import {useLoadingStore} from "./loadingStore.ts";
import i18n from "../config/i18n";

export const useGameStore = defineStore('game', () => {
    const hubUrl = '/hubs/game'

    const dataPuckStore = useDataPuckStore()
    const notificationStore = useNotificationStore()
    const loadingStore = useLoadingStore()

    const game = ref<Game>()

    const connection = ref<signalR.HubConnection | null>(null)

    async function callExternalOperation<T>(action: () => Promise<T>, withLoading: boolean = true): Promise<T | null> {
        if (withLoading){
            loadingStore.start('game')
        }

        try {
            return await action();
        } catch (err) {
            return null;
        } finally {
            if (withLoading){
                loadingStore.stop('game')
            }
        }
    }

    async function disconnect(): Promise<void> {
        if(connection.value){
            await connection.value.stop();
        }
    }

    async function connectToGame(): Promise<void> {
        const locale = (i18n as any)?.global?.locale?.value ?? 'en'

        connection.value = new signalR.HubConnectionBuilder()
            .withUrl(`${hubUrl}?culture=${encodeURIComponent(locale)}`, {
                withCredentials: true
            })
            .withAutomaticReconnect()
            .build()

        connection.value.on("ForceDisconnect", async () => {
            await disconnect();
        });

        connection.value.on('GameChangedNotify', (game: Game) => {
            updateGame(game)
        })

        connection.value.on('Error', (message: string) => {
            notificationStore.notify(message, 'error')
        })

        connection.value.on('Warning', (message: string) => {
            notificationStore.notify(message, 'warning')
        })

        connection.value.on('UnauthorizedError', async () => {
            await router.push({ name: 'Login' })
        })

        connection.value.on('GameNotFoundError', () => {
            updateGame(undefined)
        })

        connection.value.onreconnecting(() => {
        })

        connection.value.onreconnected(async () => {
            const gameId = game.value?.id;

            await connection.value!.invoke<Game>('JoinGame', null, gameId)
        })

        connection.value.onclose(() => {
            updateGame(undefined)
        })

        await connection.value.start()
    }

    function updateGame(updatedGame?: Game): void {
        game.value = updatedGame
    }

    async function createGame(request: CreateGameRequest) {
        await callExternalOperation(async (): Promise<void> => {
            const response = await GameApi.create(request)
            updateGame(response.data)
            
            await router.push({ name: 'Game', params: { id: game.value?.id } })
        });
    }

    async function joinGame(shortCode: string | null = null, gameId: string | null = null) {
        await callExternalOperation(async (): Promise<void> => {
            await connectToGame();
            await connection.value!.invoke('JoinGame', shortCode, gameId)

            if(game.value){
                if(game.value.settings.dataPuck == GameDataPack.DotaHeroes){
                    await dataPuckStore.loadDota2Heroes()
                }
                await router.push({ name: 'Game', params: { id: game.value.id } })
            }
        });
    }

    async function leaveGame(): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('LeaveGame', game.value!.id)
            await router.push({ name: 'Games' })

            await disconnect();
        });
    }

    async function startRound(): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('StartRound', game.value!.id)
        }, false);
    }

    async function startVoting(targetUserId: string): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('StartVoting', game.value!.id, targetUserId)
        }, false);
    }

    async function vote(agreeWithVote: boolean): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('Vote', game.value!.id, agreeWithVote)
        }, false);
    }

    async function selectTarget(targetId: number): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('SelectTarget', game.value!.id, targetId)
        }, false);
    }

    async function setDataPuckItemState(targetId: number, state: GameDataPuckItemState): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('SetDataPuckItemState', game.value!.id, targetId, state)
        }, false);
    }

    async function resetDataPuckItemStates(): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('ResetDataPuckItemStates', game.value!.id)
        }, false);
    }

    async function addChatMessage(content: string, isSpyMessage: boolean): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await connection.value!.invoke('AddMessage', game.value!.id, content, isSpyMessage)
        }, false);
    }

    async function reconnect(): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            if(connection.value){
                const gameId = game.value?.id;
                await disconnect()
                await joinGame(null, gameId);
            }
        }, false);
    }

    return {
        game,
        disconnect,
        reconnect,
        createGame,
        joinGame,
        leaveGame,
        startRound,
        startVoting,
        vote,
        selectTarget,
        setDataPuckItemState,
        resetDataPuckItemStates,
        addChatMessage
    }
})

