import {GameDataPack} from "./gameDataPack.ts";

export interface GameRoomSettings {
    roundDurationInSeconds: number
    spiesCount: string
    dataPuck: GameDataPack
}