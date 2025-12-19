import {defineStore} from "pinia";
import {ref} from "vue";
import {Dota2Hero} from "../types/api.ts";
import DataApi from "../api/dataApi.ts";

export const useDataPuckStore = defineStore('DataPuckStore', () => {
    const dota2Heroes = ref<Dota2Hero[]>([])
    const loading = ref(false)

    async function callExternalOperation<T>(action: () => Promise<T>, withLoading: boolean = true): Promise<T | null> {
        if (withLoading) loading.value = true;

        try {
            return await action();
        } catch (err) {
            return null;
        } finally {
            if (withLoading) loading.value = false;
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
        dota2Heroes,
        loadDota2Heroes
    }
})