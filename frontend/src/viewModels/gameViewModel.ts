import {defineStore} from "pinia";
import {useGameStore} from "../stores/gameStore.ts";
import {computed, ref, watch} from "vue";
import {GameState} from "../types/game/gameState.ts";
import {useAuthStore} from "../stores/authStore.ts";
import {useDataPuckStore} from "../stores/dataPuckStore.ts";
import {CountdownTimer} from "../utils/timer.ts";

export const useGameViewModel = defineStore('gameViewModel', () => {
    const gameStore = useGameStore()
    const authStore = useAuthStore()
    const dataPuckStore = useDataPuckStore()

    const selectedTargetId = ref<number | null>(null);

    const game = computed(() => gameStore.game)

    const roundDetails = computed(() => game.value?.roundDetails)
    const settings = computed(() => game.value?.settings)
    const vote = computed(() => game.value?.vote)

    // Состояние игры
    const isWaiting = computed(() => game.value?.state === GameState.WaitingForPlayers)
    const isInProgress = computed(() => game.value?.state === GameState.InProgress)
    const isRoundFinished = computed(() => game.value?.state === GameState.RoundFinished)

    const isVoting = computed(() => isInProgress.value && vote.value != null)
    const isTargetSelected = computed(() => selectedTargetId.value != null)

    // -----------------------------
    // Таймеры
    // -----------------------------
    const roundTimer = new CountdownTimer(
        () => game.value?.roundStartedAt ?? null,
        () => game.value?.settings.roundDurationInSeconds ?? 0
    )
    roundTimer.watchSource(game)

    const voteTimer = new CountdownTimer(
        () => vote.value?.startedAt ?? null,
        () => 15
    )
    voteTimer.watchSource(vote)

    // -----------------------------
    // Игроки
    // -----------------------------
    const me = computed(() =>  game.value?.players.find(p => p.userId === authStore.user?.userId))

    const players = computed(() => game.value?.players ?? [])
    const activePlayers = computed(() => players.value.filter(p => p.isConnected))
    const spies = computed(() => players.value.filter(p => p.isSpy))
    const civilians = computed(() => players.value.filter(p => p.isSpy === false))

    const accusedPlayer = computed(() => players.value.find(p => p.userId === game.value?.vote?.targetUserId))

    // -----------------------------
    // Шпион
    // -----------------------------
    const spyTargetDota2Hero = computed(() => dataPuckStore.dota2Heroes.find(x=>x.id === game.value?.spyTargetId))
    const selectedDota2Hero = computed(() => dataPuckStore.dota2Heroes.find(x=>x.id === selectedTargetId.value))

    // -----------------------------
    // Голосование
    // -----------------------------
    const canVote = computed(() => !!(isInProgress.value && me.value?.isConnected && !me.value.isEliminated
        && me.value.voteCount < (settings.value?.voteCount ?? 0) && !isVoting.value))
    const meVoted = computed(() => isVoting.value && !!me.value && (
        vote.value?.agreeingUserIds.includes(me.value.userId)
        || vote.value?.disagreeingUserIds.includes(me.value.userId)))
    const maxVoteAgreeingCount = computed(() => {
        const activePlayers = game.value?.players.filter(x=>!x.isEliminated).length ?? 0;
        const spiesInGame = (settings.value?.spiesCount ?? 0) - ((game.value?.players.length ?? 0) - activePlayers);

        return activePlayers - spiesInGame;
    })
    const maxVoteDisagreeingCount = computed(() =>settings.value?.spiesCount)

    const dataPuck = computed(() => game.value?.settings.dataPuck)

    watch(() => [game.value?.id, game.value?.roundStartedAt, game.value?.state], () => {
        selectedTargetId.value = null
    })

    function showConfirmationSelectModal(id: number){
        selectedTargetId.value = id;
    }

    function hideConfirmationSelectModal(){
        selectedTargetId.value = null;
    }

    function getPlayer(userId: string) {
        return game.value?.players.find(p => p.userId === userId)
    }

    // -----------------------------
    // Чат
    // -----------------------------
    const chatGeneralMessages = computed(() => game.value?.chat.generalMessages ?? [])
    const chatSpyMessages = computed(() => game.value?.chat.spyMessages ?? [])

    return {
        // raw
        game,
        roundDetails,
        vote,
        settings,

        // states
        isWaiting,
        isInProgress,
        isRoundFinished,
        isVoting,

        // timers
        roundTimer,
        voteTimer,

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
        isTargetSelected,

        chatGeneralMessages,
        chatSpyMessages,

        getPlayer
    }
})
