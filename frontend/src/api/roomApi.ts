import axios from "../config/axios.ts";
import {JoinRoomResponse, RoomResponse} from "../types/api.ts";



export default class RoomApi {
    public static async join(shortCode: string | null = null, roomId: string | null = null) {
        return await axios.post<JoinRoomResponse>('/rooms/join', {shortCode, roomId})
    }

    public static async fetchRoom(roomId: string) {
        return await axios.get<RoomResponse>(`/rooms/${roomId}`)
    }

    public static async startGame(roomId: string) {
        return await axios.post(`/rooms/${roomId}/start`)
    }

    public static async leaveRoom(roomId: string) {
        return await axios.post(`/rooms/${roomId}/leave`)
    }
}