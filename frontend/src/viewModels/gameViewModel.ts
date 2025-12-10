import {defineStore} from "pinia";
import {useGameStore} from "../stores/gameStore.ts";
import {computed, ref, watch} from "vue";
import {GameState} from "../types/game/gameState.ts";
import {useAuthStore} from "../stores/authStore.ts";

export const useGameViewModel = defineStore('gameViewModel', () => {
    const gameStore = useGameStore()
    const authStore = useAuthStore()

    const game = computed(() => gameStore.gameRoom)

    // Состояние игры
    const isWaiting = computed(() => game.value?.state === GameState.WaitingForPlayers)
    const isInProgress = computed(() => game.value?.state === GameState.InProgress)
    const isRoundFinished = computed(() => game.value?.state === GameState.RoundFinished)
    const isGameFinished = computed(() => game.value?.state === GameState.Finished)

    // -----------------------------
    // Раунд — таймер
    // -----------------------------
    const timePassed = ref(0)
    const timeLeft = ref(0)
    let interval: number | null = null

    function updateTimer() {
        if (!game.value?.roundStartedAt) return

        const start = new Date(game.value.roundStartedAt).getTime()
        const now = Date.now()

        const passed = (now - start) / 1000
        timePassed.value = passed

        const duration = game.value.settings.roundDurationInSeconds
        timeLeft.value = Math.max(duration - passed, 0)

        // TODO: Временно отключена функция завершения игры по таймеру
        // if (timeLeft.value <= 0) {
        //   // Логика завершения раунда
        // }
    }

    function format(sec: number) {
        const total = Math.floor(sec)
        const minutes = Math.floor(total / 60)
        const seconds = total % 60
        return `${minutes}:${seconds.toString().padStart(2, '0')}`
    }

    const formattedRoundTimeLeft = computed(() => format(timeLeft.value))
    const formattedRoundTimeTotal = computed(() => format(game.value?.settings.roundDurationInSeconds ?? 0))

    watch(
        game,
        (newGame, _, onCleanup) => {
            // сбрасываем старый интервал
            if (interval) clearInterval(interval)

            if (newGame?.roundStartedAt) {
                updateTimer()
                interval = window.setInterval(updateTimer, 1000)

                // очистка интервала при смене комнаты/игры
                onCleanup(() => {
                    if (interval) clearInterval(interval)
                })
            } else {
                timePassed.value = 0
                timeLeft.value = 0
            }
        },
        { immediate: true }
    )

    // -----------------------------
    // Игроки
    // -----------------------------
    const me = computed(() =>  game.value?.players.find(p => p.userId === authStore.user!.discordId)!)

    const players = computed(() => game.value?.players ?? [])

    // сортировка удобная для UI
    const activePlayers = computed(() => players.value.filter(p => p.isActive))
    const spies = computed(() => players.value.filter(p => p.isSpy))
    const civilians = computed(() => players.value.filter(p => !p.isSpy))

    return {
        // raw
        game,

        // states
        isWaiting,
        isInProgress,
        isRoundFinished,
        isGameFinished,

        // round
        formattedRoundTimeLeft,
        formattedRoundTimeTotal,

        // players
        players,
        activePlayers,
        spies,
        civilians,
        me,
    }
})