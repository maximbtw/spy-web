export interface GameResultDetails {
    resultMessage: string
    items: GameResultDetailsItem[]
}

export interface GameResultDetailsItem {
    userId: string
    initialPoints: number
    finalPoints: number
}