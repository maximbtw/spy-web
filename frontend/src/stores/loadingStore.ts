import {defineStore} from "pinia"
import {computed, ref} from "vue"

export const useLoadingStore = defineStore('loading', () => {
    const activeProcesses = ref(new Map<string, number>())

    function start(key: string): void {
        activeProcesses.value.set(key, (activeProcesses.value.get(key) ?? 0) + 1)
    }

    function stop(key: string): void {
        const count = activeProcesses.value.get(key) ?? 0
        if (count <= 1) {
            activeProcesses.value.delete(key)
        } else {
            activeProcesses.value.set(key, count - 1)
        }
    }

    const isLoading = (key: string) => activeProcesses.value.has(key)
    const isAnyLoading = computed(() => activeProcesses.value.size > 0)

    return {start, stop, isLoading, isAnyLoading}
})
