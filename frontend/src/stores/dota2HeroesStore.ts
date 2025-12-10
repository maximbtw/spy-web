import {defineStore} from "pinia";
import {computed, ref} from "vue";
import {Dota2Hero} from "../types/api.ts";
import DataApi from "../api/dataApi.ts";

export const useDota2HeroesStore = defineStore('dota2Heroes', () => {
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
            
            // Выбираем случайного героя как current
            if (heroes.value.length > 0) {
                const randomIndex = Math.floor(Math.random() * heroes.value.length)
                heroes.value[randomIndex].current = true
            }
        } catch (err: any) {
            error.value = err.response?.data?.message || 'Failed to load characters'
            console.error('Failed to load characters:', err)
        } finally {
            loading.value = false
        }
    }

    function cardEliminated(id: number, isSpy: boolean = false): void {
        const hero = heroes.value.find(elem => elem.id === id)
        // Защита: нельзя изменять статус героя с current = true
        // Для шпиона: вообще не показываем current статус
        if (hero && (!hero.current || isSpy)) {
            // Сбрасываем подозрение при изменении eliminated
            hero.spySuspicion = false;
            hero.eliminated = !hero.eliminated;
        }
    }

    function toggleSpySuspicion(id: number): void {
        const hero = heroes.value.find(elem => elem.id === id)
        // Для шпиона current герои выглядят как обычные
        if (hero) {
            // Сбрасываем eliminated при установке подозрения
            if (!hero.spySuspicion) {
                hero.eliminated = false;
            }
            hero.spySuspicion = !hero.spySuspicion;
        }
    }

    return {
        heroes,
        gropedHeroes,
        heroTypes,
        loading,
        error,
        cardEliminated: cardEliminated,
        toggleSpySuspicion,
        load,
    }
})
