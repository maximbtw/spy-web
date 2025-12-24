import {GameRoundOutcome} from "./gameRoundOutcome.ts";

export interface GameResultDetails {
    outcome: GameRoundOutcome
    items: GameResultDetailsItem[]
}

export interface GameResultDetailsItem {
    userId: string
    initialPoints: number
    finalPoints: number
}