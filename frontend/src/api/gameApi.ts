import axios from "../config/axios.ts";
import {Game} from "../types/game/game.ts";
import {CreateGameRequest} from "../types/api.ts";

export default class GameApi {
    public static async create(request: CreateGameRequest) {
        return await axios.post<Game>('/game/create-game', request)
    }
}