import {GamePlayer} from "./gamePlayer.ts";
import {GameSettings} from "./gameSettings.ts";
import {GameState} from "./gameState.ts";
import {GameVote} from "./gameVote.ts";
import {GameResultDetails} from "./gameResultDetails.ts";
import {GameDataPuckItem} from "./gameDataPuckItem.ts";
import {GameChat} from "./gameChat.ts";

export interface Game {
    id: string
    shortCode: string
    state: GameState
    settings: GameSettings
    players: GamePlayer[]
    spyTargetId: number | null
    roundStartedAt: string | null
    vote: GameVote | null,
    roundDetails: GameResultDetails | null
    dataPuckItems: GameDataPuckItem[]
    chat: GameChat
}