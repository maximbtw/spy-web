import {GameDataPack} from "./game/gameDataPack.ts";

export interface UserInfo {
  userId: string
  username: string
  avatarUrl: string
}

export interface CreateGameRequest {
    roundDurationInSeconds: number,
    spiesCount: number,
    voteCount: number,
    totalDataPuckItems: number | null,
    dataPuck: GameDataPack
}

export interface Dota2Hero {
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


