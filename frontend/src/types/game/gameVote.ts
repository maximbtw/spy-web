export interface GameVote {
    targetUserId: string
    agreeingUserIds: string[]
    disagreeingUserIds: string[]
    startedAt: string
}