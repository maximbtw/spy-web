export interface GameRoomPlayer {
    userId: string
    username: string
    avatarUrl: string
    state: string
    isHost: boolean
    isActive: boolean
    isSpy: boolean
    voteCount: number
}