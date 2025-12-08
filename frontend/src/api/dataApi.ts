import axios from "../config/axios.ts";
import {type Dota2Hero } from "../types/api.ts";


export default class DataApi {
    public static async getDota2Heroes() {
        return await axios.get<Dota2Hero[]>(`/data/dota2-heroes`);
    }
}