export interface GameRoomPlayer {
    userId: string
    username: string
    avatarUrl: string
    state: string
    spyTargetId: string | null
    isHost: boolean
    isActive: boolean
    isSpy: boolean
}