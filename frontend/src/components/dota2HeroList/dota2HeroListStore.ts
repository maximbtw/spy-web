import {defineStore} from "pinia";
import {computed, reactive, ref} from "vue";
import {useDataPuckStore} from "../../stores/dataPuckStore.ts";
import {dota2HeroListItem} from "./dota2HeroListItem.ts";
import {Dota2HeroListHelper} from "./dota2HeroListHelper.ts";

export const useDota2HeroListStore = defineStore('dota2Heroes', () => {
    const dataPuckStore = useDataPuckStore();

    const heroes = ref(
        dataPuckStore.dota2Heroes.map(hero => reactive(Dota2HeroListHelper.mapToListItem(hero)))
    )
    const showHeroIds = ref<number[] | null>(null)

    const loading = computed(()=>dataPuckStore.loading)
    const error = computed(()=>dataPuckStore.error)

    const heroTypes = computed(() => Object.keys(groupedHeroes.value).sort())

    const filteredHeroes = computed(() => {
        if (!heroes.value.length) return []
        let result = heroes.value
        if (showHeroIds.value) {
            result = heroes.value.filter(hero => showHeroIds.value!.includes(hero.id))
        }
        return result
    })

    const groupedHeroes = computed(() => {
        const grouped: Record<string, dota2HeroListItem[]> = {}
        filteredHeroes.value.forEach(hero => {
            if (!grouped[hero.primary_attr]) grouped[hero.primary_attr] = []
            grouped[hero.primary_attr].push(hero)
        })
        return grouped
    })

    function toggleEliminated(id: number) {
        const hero = heroes.value.find(h => h.id === id)
        if (!hero) return

        hero.spySuspicion = false
        hero.eliminated = !hero.eliminated
    }

    function toggleSpySuspicion(id: number) {
        const hero = heroes.value.find(h => h.id === id)
        if (!hero) return

        hero.eliminated = false
        hero.spySuspicion = !hero.spySuspicion
    }

    return {
        heroes,
        filteredHeroes,
        groupedHeroes,
        heroTypes,
        loading,
        error,
        toggleEliminated,
        toggleSpySuspicion
    }
})
