import axios from "../config/axios.ts";
import {type Dota2Hero, GameDataPackType } from "../types/api.ts";


export default class DataApi {
    public static async getData(type: GameDataPackType) {
        return await axios.get<Dota2Hero[]>(`/data/${type}`);
    }
}