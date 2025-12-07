export interface UserInfo {
  discordId: string
  username: string
  avatarUrl: string
}

export interface CreateRoomRequest {
}

export interface CreateRoomResponse {
  roomId: string
  shortCode: string
  link: string
}

export interface JoinRoomRequest {
  shortCode?: string | null
  roomId?: string | null
}

export interface JoinRoomResponse {
  roomId: string
}

export interface PlayerDto {
  userId: string
  username: string
  avatarUrl: string
  role: string | null
  isHost: boolean
}

export interface RoomResponse {
  id: string
  shortCode: string
  players: PlayerDto[]
  state: string
  currentRole: string | null
  location: string | null
  isHost: boolean
}

export interface StartGameRequest {
  location?: string | null
}

export interface Character {
  id: number
  name: string
  localized_name: string
  primary_attr: string
  attack_type: string
  roles: string[]
  legs: number
  url: string
  imageUrl: string
}


