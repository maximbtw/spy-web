import {defineStore} from "pinia"
import {ref} from "vue"
import type {Dota2Hero} from "../types/api.ts"
import DataApi from "../api/dataApi.ts"
import {useLoadingStore} from "./loadingStore.ts"
import {reportError} from "../utils/reportError.ts"

export const useDataPuckStore = defineStore('DataPuckStore', () => {
    const dota2Heroes = ref<Dota2Hero[]>([])
    const loadingStore = useLoadingStore()
    let pendingLoad: Promise<Dota2Hero[]> | null = null

    async function fetchHeroes(): Promise<Dota2Hero[]> {
        loadingStore.start('dataPuck')
        try {
            const response = await DataApi.getDota2Heroes()
            dota2Heroes.value = response.data
            return dota2Heroes.value
        } catch (error: unknown) {
            reportError(error, 'Unable to load heroes. Please try again.')
            return []
        } finally {
            loadingStore.stop('dataPuck')
        }
    }

    async function loadDota2Heroes(): Promise<Dota2Hero[]> {
        if (dota2Heroes.value.length) return dota2Heroes.value
        if (!pendingLoad) {
            pendingLoad = fetchHeroes().finally(() => { pendingLoad = null })
        }
        return await pendingLoad
    }

    return {dota2Heroes, loadDota2Heroes}
})
