import {GameDataPuckItemState} from "../../types/game/gameDataPuckItemState.ts";

export interface dota2HeroListItem {
    id: number
    localized_name: string
    primary_attr: string
    attack_type: string
    roles: string[]
    url: string
    imageUrl: string
    state: GameDataPuckItemState
}
