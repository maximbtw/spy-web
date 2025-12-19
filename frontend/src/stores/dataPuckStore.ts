import {defineStore} from "pinia";
import {ref} from "vue";
import {Dota2Hero} from "../types/api.ts";
import DataApi from "../api/dataApi.ts";
import {useLoadingStore} from "./loadingStore.ts";

export const useDataPuckStore = defineStore('DataPuckStore', () => {
    const dota2Heroes = ref<Dota2Hero[]>([])

    const loadingStore = useLoadingStore()

    async function callExternalOperation<T>(action: () => Promise<T>): Promise<T | null> {
        loadingStore.start('dataPuck')

        try {
            return await action();
        } catch (err) {
            return null;
        } finally {
            loadingStore.stop('dataPuck')
        }
    }

    async function loadDota2Heroes(): Promise<Dota2Hero[]> {
        if (!dota2Heroes.value.length && !loadingStore.isLoading('dataPuck')) {
            await callExternalOperation(async (): Promise<void> => {
                const response = await DataApi.getDota2Heroes()
                dota2Heroes.value = response.data
            });
        }
        return dota2Heroes.value
    }

    return {
        dota2Heroes,
        loadDota2Heroes
    }
})