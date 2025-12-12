import {GameDataPack} from "./gameDataPack.ts";

export interface GameRoomSettings {
    roundDurationInSeconds: number
    spiesCount: number
    voteCount: number
    dataPuck: GameDataPack
}