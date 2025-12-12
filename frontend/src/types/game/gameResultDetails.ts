export interface GameResultDetails {
    items: GameResultDetailsItem[]
}

export interface GameResultDetailsItem {
    userId: string
    difference: number
}