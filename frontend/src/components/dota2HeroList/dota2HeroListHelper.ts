import {Dota2Hero} from "../../types/api.ts";
import {dota2HeroListItem} from "./dota2HeroListItem.ts";
import {GameDataPuckItemState} from "../../types/game/gameDataPuckItemState.ts";

export class Dota2HeroListHelper {
    public static mapToListItem(hero: Dota2Hero, state: GameDataPuckItemState): dota2HeroListItem {
        return {
            id: hero.id,
            localized_name: hero.localized_name,
            primary_attr: hero.primary_attr,
            attack_type: hero.attack_type,
            roles: hero.roles,
            url: hero.url,
            imageUrl: hero.imageUrl,
            state: state
        }
    }
}