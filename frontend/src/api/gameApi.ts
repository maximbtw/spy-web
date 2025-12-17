import axios from "../config/axios.ts";
import {Game} from "../types/game/game.ts";
import {CreateRoomRequest} from "../types/api.ts";

export default class GameApi {
    public static async create(request: CreateRoomRequest) {
        return await axios.post<Game>('/game/create-room', request)
    }
}