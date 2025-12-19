import {defineStore} from "pinia";
import {computed, ref} from "vue";

export const useLoadingStore = defineStore('loading', () => {
    const activeProcesses = ref(new Set<string>())

    const start = (key: string) => {
        const next = new Set(activeProcesses.value)
        next.add(key)
        activeProcesses.value = next
    }

    const stop = (key: string) => {
        const next = new Set(activeProcesses.value)
        next.delete(key)
        activeProcesses.value = next
    }

    const isLoading = (key: string) => activeProcesses.value.has(key)

    const isAnyLoading = computed(() => activeProcesses.value.size > 0)

    return { start, stop, isLoading, isAnyLoading }
})