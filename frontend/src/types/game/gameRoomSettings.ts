import {GameDataPackType} from "./gameDataPack.ts";

export interface GameRoomSettings {
    roundDurationInSeconds: number
    spiesCount: string
    dataPuck: GameDataPackType
}