import {GameDataPack} from "./gameDataPack.ts";

export interface GameSettings {
    roundDurationInSeconds: number
    spiesCount: number
    voteCount: number
    dataPuck: GameDataPack
}