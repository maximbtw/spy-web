import {defineStore} from "pinia";
import {ref} from "vue";
import {Dota2Hero} from "../types/api.ts";
import DataApi from "../api/dataApi.ts";

export const useDataPuckStore = defineStore('DataPuckStore', () => {
    const dota2Heroes = ref<Dota2Hero[]>([])
    const loading = ref(false)
    const error = ref<string | null>(null)

    async function callExternalOperation<T>(action: () => Promise<T>): Promise<T | null> {
        loading.value = true;
        error.value = null
        try {
            return await action();
        }catch (err: any) {
            error.value = err.response?.data?.message
            throw err
        }
        finally {
            loading.value = false;
        }
    }

    async function loadDota2Heroes(): Promise<Dota2Hero[]> {
        if (!dota2Heroes.value.length && !loading.value) {
            await callExternalOperation(async (): Promise<void> => {
                const response = await DataApi.getDota2Heroes()
                dota2Heroes.value = response.data
            });
        }
        return dota2Heroes.value
    }

    return {
        loading,
        error,
        dota2Heroes,
        loadDota2Heroes
    }
})