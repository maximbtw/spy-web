import {defineStore} from "pinia";
import {ref} from "vue";
import {GameVote} from "../types/game/gameVote.ts";

export const useVoteStore = defineStore('vote', () => {
    const vote = ref<GameVote | null>(null)

    return {
        vote,
    }
})