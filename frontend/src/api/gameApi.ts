import axios from "../config/axios.ts";
import {GameRoom} from "../types/game/gameRoom.ts";
import {CreateRoomRequest} from "../types/api.ts";

export default class GameApi {
    public static async create(request: CreateRoomRequest) {
        return await axios.post<GameRoom>('/game/create-room', request)
    }
}