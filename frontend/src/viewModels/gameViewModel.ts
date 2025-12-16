import {defineStore} from "pinia";
import {useGameStore} from "../stores/gameStore.ts";
import {computed, ref, watch} from "vue";
import {GameState} from "../types/game/gameState.ts";
import {useAuthStore} from "../stores/authStore.ts";
import {useDataPuckStore} from "../stores/dataPuckStore.ts";

export const useGameViewModel = defineStore('gameViewModel', () => {
    const gameStore = useGameStore()
    const authStore = useAuthStore()
    const dataPuckStore = useDataPuckStore()

    const selectedTargetId = ref<number | null>(null);

    const game = computed(() => gameStore.gameRoom)

    const roundDetails = computed(() => game.value?.roundDetails)
    const settings = computed(() => game.value?.settings)
    const vote = computed(() => game.value?.vote)

    // Состояние игры
    const isWaiting = computed(() => game.value?.state === GameState.WaitingForPlayers)
    const isInProgress = computed(() => game.value?.state === GameState.InProgress)
    const isRoundFinished = computed(() => game.value?.state === GameState.RoundFinished)
    const isGameFinished = computed(() => game.value?.state === GameState.Finished)

    const isVoting = computed(() => isInProgress && vote.value !== null)
    const isTargetSelected = computed(() => selectedTargetId.value != null)

    // -----------------------------
    // Раунд — таймер
    // -----------------------------
    const timeLeft = ref(0)
    let interval: number | null = null

    function updateTimer() {
        if (!game.value?.roundStartedAt) return

        const start = new Date(game.value.roundStartedAt).getTime()
        const now = Date.now()

        const passed = (now - start) / 1000
        const duration = game.value.settings.roundDurationInSeconds
        timeLeft.value = Math.max(duration - passed, 0)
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
            if (interval) clearInterval(interval)
            if (newGame?.roundStartedAt) {
                updateTimer()
                interval = window.setInterval(updateTimer, 1000)
                onCleanup(() => {
                    if (interval) clearInterval(interval)
                })
            } else {
                timeLeft.value = 0
            }
        },
        { immediate: true }
    )

    // -----------------------------
    // Игроки
    // -----------------------------
    const me = computed(() =>  game.value?.players.find(p => p.userId === authStore.user?.discordId)!)

    const players = computed(() => game.value?.players ?? [])
    const activePlayers = computed(() => players.value.filter(p => p.isConnected))
    const spies = computed(() => players.value.filter(p => p.isSpy))
    const civilians = computed(() => players.value.filter(p => !p.isSpy))

    const accusedPlayer = computed(() => players.value.find(p => p.userId === game.value?.vote?.targetUserId))

    // -----------------------------
    // Шпион
    // -----------------------------
    const spyTargetDota2Hero = computed(() => {
        console.log(dataPuckStore.dota2Heroes)

        return dataPuckStore.dota2Heroes.find(x=>x.id === game.value?.spyTargetId)!
    })
    const selectedDota2Hero = computed(() => dataPuckStore.dota2Heroes.find(x=>x.id === selectedTargetId.value)!)

    // -----------------------------
    // Голосование
    // -----------------------------
    const canVote = computed(() => me.value?.voteCount < settings.value?.voteCount! && !isVoting.value)
    const meVoted = computed(() => isVoting && vote.value?.agreeingUserIds.includes(me.value.userId))
    const maxVoteAgreeingCount = computed(() => {
        const activePlayers = game.value?.players.filter(x=>!x.isEliminated).length!;
        const spiesInGame = settings.value?.spiesCount! - (game.value?.players.length! - activePlayers);

        return activePlayers - spiesInGame;
    })
    const maxVoteDisagreeingCount = computed(() =>settings.value?.spiesCount)

    const dataPuck = computed(() => game.value?.settings.dataPuck)

    function showConfirmationSelectModal(id: number){
        selectedTargetId.value = id;
    }

    function hideConfirmationSelectModal(){
        selectedTargetId.value = null;
    }

    return {
        // raw
        game,
        roundDetails,
        vote,

        // states
        isWaiting,
        isInProgress,
        isRoundFinished,
        isGameFinished,
        isVoting,

        // round
        timeLeft,
        formattedRoundTimeLeft,
        formattedRoundTimeTotal,

        // players
        players,
        activePlayers,
        spies,
        civilians,
        me,
        accusedPlayer,

        dataPuck,
        spyTargetDota2Hero,
        selectedDota2Hero,

        canVote,
        meVoted,
        maxVoteAgreeingCount,
        maxVoteDisagreeingCount,

        showConfirmationSelectModal,
        hideConfirmationSelectModal,
        isTargetSelected
    }
})