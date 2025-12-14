export interface GameResultDetails {
    resultMessage: string
    items: GameResultDetailsItem[]
}

export interface GameResultDetailsItem {
    userId: string
    username: string
    avatarUrl: string
    initialPoints: number
    finalPoints: number
}