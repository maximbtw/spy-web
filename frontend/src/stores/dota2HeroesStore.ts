import {defineStore} from "pinia";
import {computed, ref} from "vue";
import {Dota2Hero} from "../types/api.ts";
import DataApi from "../api/dataApi.ts";

export const useDota2HeroesStore = defineStore('game', () => {
    const heroes = ref<Dota2Hero[]>([])
    const loading = ref(false)
    const error = ref<string | null>(null)

    const gropedHeroes = computed(() => {
        const grouped: Record<string, Dota2Hero[]> = {}
        heroes.value.forEach(char => {
            const attr = char.primary_attr
            if (!grouped[attr]) {
                grouped[attr] = []
            }
            grouped[attr].push(char)
        })
        return grouped
    })

    const heroTypes = computed(() => {
        return Object.keys(gropedHeroes.value).sort()
    })

    async function load(): Promise<void> {
        try {
            loading.value = true
            error.value = null
            const response = await DataApi.getDota2Heroes()
            heroes.value = response.data
        } catch (err: any) {
            error.value = err.response?.data?.message || 'Failed to load characters'
            console.error('Failed to load characters:', err)
        } finally {
            loading.value = false
        }
    }

    function cardEliminated(id: number): void {
        const hero = heroes.value.find(elem => elem.id === id)
        hero!.eliminated = !hero!.eliminated;
    }

    return {
        heroes,
        gropedHeroes,
        heroTypes,
        loading,
        error,
        cardEliminated: cardEliminated,
        load,
    }
})
