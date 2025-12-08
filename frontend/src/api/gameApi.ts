import axios from "../config/axios.ts";
import {GameRoom} from "../types/game/gameRoom.ts";

export default class GameApi {
    public static async create() {
        return await axios.post<GameRoom>('/game/create', {})
    }
}