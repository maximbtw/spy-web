import axios from "../config/axios.ts";
import {UserInfo} from "../types/api.ts";


export default class AuthApi {
    public static async GetCurrentUser() {
        return await axios.get<UserInfo>('/auth/me');
    }

    public static async Logout() {
        return await axios.post('/auth/logout');
    }
}