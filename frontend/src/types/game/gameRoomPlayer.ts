export interface GameRoomPlayer {
    userId: string
    username: string
    avatarUrl: string

    isHost: boolean
    isConnected: boolean
    isSpy: boolean
    isEliminated: boolean

    voteCount: number
    points: number
    spyTargetId: number | null
}