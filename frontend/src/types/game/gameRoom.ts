import {GameRoomPlayer} from "./gameRoomPlayer.ts";
import {GameRoomSettings} from "./gameRoomSettings.ts";
import {GameState} from "./gameState.ts";
import {GameVote} from "./gameVote.ts";
import {GameResultDetails} from "./gameResultDetails.ts";
import {GameDataPuckItem} from "./gameDataPuckItem.ts";
import {GameChat} from "./gameChat.ts";

export interface GameRoom {
    id: string
    shortCode: string
    state: GameState
    settings: GameRoomSettings
    players: GameRoomPlayer[]
    spyTargetId: number | null
    roundStartedAt: string | null
    vote: GameVote | null,
    roundDetails: GameResultDetails | null
    dataPuckItems: GameDataPuckItem[]
    chat: GameChat
}