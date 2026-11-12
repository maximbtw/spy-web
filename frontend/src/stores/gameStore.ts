import {defineStore} from 'pinia'
import {ref, shallowRef} from 'vue'
import * as signalR from '@microsoft/signalr'
import type {Game} from "../types/game/game.ts"
import GameApi from "../api/gameApi.ts"
import type {CreateGameRequest} from "../types/api.ts"
import {useDataPuckStore} from "./dataPuckStore.ts"
import {GameDataPack} from "../types/game/gameDataPack.ts"
import {GameDataPuckItemState} from "../types/game/gameDataPuckItemState.ts"
import router from "../config/router.ts"
import {useNotificationStore} from "./notificationStore.ts"
import {useLoadingStore} from "./loadingStore.ts"
import {useAuthStore} from "./authStore.ts"
import i18n from "../config/i18n"
import {reportError} from "../utils/reportError.ts"

export const useGameStore = defineStore('game', () => {
    const dataPuckStore = useDataPuckStore()
    const notificationStore = useNotificationStore()
    const loadingStore = useLoadingStore()
    const game = ref<Game>()
    const connection = shallowRef<signalR.HubConnection | null>(null)
    let pendingConnection: Promise<void> | null = null
    let pendingInvocation: Promise<unknown> = Promise.resolve()
    let serverErrorVersion = 0

    async function callExternalOperation(
        action: () => Promise<boolean | void>,
        withLoading = true
    ): Promise<boolean> {
        if (withLoading) loadingStore.start('game')
        try {
            return (await action()) !== false
        } catch (error: unknown) {
            reportError(error, 'Game operation failed. Please try again.')
            return false
        } finally {
            if (withLoading) loadingStore.stop('game')
        }
    }

    async function disconnect(): Promise<void> {
        const current = connection.value
        connection.value = null
        game.value = undefined
        if (current) {
            try {
                await current.stop()
            } catch (error: unknown) {
                reportError(error, 'Unable to close the game connection.')
            }
        }
    }

    async function invokeConnected(method: string, ...args: unknown[]): Promise<boolean> {
        const current = connection.value
        if (!current || current.state !== signalR.HubConnectionState.Connected) {
            notificationStore.notify('Game connection is unavailable. Please reconnect.', 'warning')
            return false
        }
        const version = serverErrorVersion
        await current.invoke(method, ...args)
        return version === serverErrorVersion
    }

    function invoke(method: string, ...args: unknown[]): Promise<boolean> {
        const result = pendingInvocation.then(() => invokeConnected(method, ...args))
        pendingInvocation = result.catch(() => undefined)
        return result
    }

    async function connectToGame(): Promise<void> {
        if (connection.value?.state === signalR.HubConnectionState.Connected) return
        if (pendingConnection) return await pendingConnection

        const current = new signalR.HubConnectionBuilder()
            .withUrl(`/hubs/game?culture=${encodeURIComponent(i18n.global.locale.value)}`, {withCredentials: true})
            .withAutomaticReconnect()
            .build()
        connection.value = current

        current.on('ForceDisconnect', async () => {
            if (connection.value !== current) return
            await disconnect()
            useAuthStore().user = null
            await callExternalOperation(async () => {
                await router.replace({name: 'Login'})
            }, false)
        })
        current.on('GameChangedNotify', (updatedGame: Game) => {
            if (connection.value === current) game.value = updatedGame
        })
        current.on('Error', (message: string) => {
            if (connection.value !== current) return
            serverErrorVersion++
            notificationStore.notify(message || 'Game operation was rejected.', 'error')
        })
        current.on('Warning', (message: string) => notificationStore.notify(message, 'warning'))
        current.on('UnauthorizedError', async () => {
            if (connection.value !== current) return
            serverErrorVersion++
            await disconnect()
            useAuthStore().user = null
            await callExternalOperation(async () => {
                await router.replace({name: 'Login'})
            }, false)
        })
        current.on('GameNotFoundError', () => {
            if (connection.value !== current) return
            serverErrorVersion++
            game.value = undefined
            notificationStore.notify('Game not found.', 'error')
        })
        current.onreconnecting(() => {
            if (connection.value === current) {
                notificationStore.notify('Connection lost. Reconnecting…', 'warning')
            }
        })
        current.onreconnected(async () => {
            if (connection.value !== current) return
            const gameId = game.value?.id
            if (!gameId) return
            await callExternalOperation(async () => {
                const joined = await invoke('JoinGame', null, gameId)
                if (joined) notificationStore.notify('Connection restored.', 'success')
                return joined
            }, false)
        })
        current.onclose(() => {
            if (connection.value !== current) return
            connection.value = null
            game.value = undefined
            notificationStore.notify('Game connection closed. Rejoin the game to continue.', 'error')
        })

        pendingConnection = current.start()
        try {
            await pendingConnection
        } catch (error: unknown) {
            if (connection.value === current) connection.value = null
            throw error
        } finally {
            pendingConnection = null
        }
    }

    async function createGame(request: CreateGameRequest): Promise<boolean> {
        return await callExternalOperation(async () => {
            const response = await GameApi.create(request)
            game.value = response.data
            await router.push({name: 'Game', params: {id: response.data.id}})
        })
    }

    async function joinGame(shortCode: string | null = null, gameId: string | null = null): Promise<boolean> {
        return await callExternalOperation(async () => {
            const alreadyJoined =
                !!gameId && game.value?.id === gameId
                && connection.value?.state === signalR.HubConnectionState.Connected
            if (!alreadyJoined) {
                await disconnect()
                await connectToGame()
                if (!await invoke('JoinGame', shortCode, gameId) || !game.value) return false
            }
            if (game.value?.settings.dataPuck === GameDataPack.DotaHeroes) {
                if (!(await dataPuckStore.loadDota2Heroes()).length) return false
            }
            if (!game.value) return false
            await router.push({name: 'Game', params: {id: game.value.id}})
        })
    }

    async function leaveGame(): Promise<boolean> {
        return await callExternalOperation(async () => {
            if (game.value && !await invoke('LeaveGame', game.value.id)) return false
            await disconnect()
            await router.push({name: 'Games'})
        })
    }

    async function invokeGame(method: string, ...args: unknown[]): Promise<boolean> {
        return await callExternalOperation(async () => {
            if (!game.value) {
                notificationStore.notify('Join a game before performing this action.', 'warning')
                return false
            }
            return await invoke(method, game.value.id, ...args)
        }, false)
    }

    const startRound = () => invokeGame('StartRound')
    const startVoting = (targetUserId: string) => invokeGame('StartVoting', targetUserId)
    const vote = (agree: boolean) => invokeGame('Vote', agree)
    const selectTarget = (targetId: number) => invokeGame('SelectTarget', targetId)
    const setDataPuckItemState = (targetId: number, state: GameDataPuckItemState) => invokeGame('SetDataPuckItemState', targetId, state)
    const resetDataPuckItemStates = () => invokeGame('ResetDataPuckItemStates')
    const addChatMessage = (content: string, secret: boolean) => invokeGame('AddMessage', content, secret)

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
