import axios from "axios";
import {UserInfo} from "../types/api.ts";

const api = axios.create({
    baseURL: '/api',
    withCredentials: true,
    headers: {
        'Content-Type': 'application/json'
    }
});

// Add response interceptor for error handling
api.interceptors.response.use(
    (response) => response,
    (error) => {
        console.error('API Error:', error.response?.status, error.response?.data || error.message);
        return Promise.reject(error);
    }
);

export default class AuthApi {
    public static async GetCurrentUser() {
        return await api.get<UserInfo>('/auth/me');
    }

    public static async Logout() {
        return await api.post('/auth/logout');
    }
}