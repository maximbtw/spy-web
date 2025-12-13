import {defineStore} from "pinia";
import {computed, ref, shallowRef, watch} from "vue";
import {useDataPuckStore} from "../../stores/dataPuckStore.ts";
import {useGameStore} from "../../stores/gameStore.ts";
import {GameDataPuckItemState} from "../../types/game/gameDataPuckItemState.ts";
import {Dota2Hero} from "../../types/api.ts";

export const useDota2HeroLisViewModel = defineStore('dota2HeroesViewModel', () => {
    const dataPuckStore = useDataPuckStore();
    const gameStore = useGameStore();

    const searchText = ref("")

    const rangedFilter = ref(true);
    const meleeFilter = ref(true);

    const carryFilter = ref(true);
    const supportFilter = ref(true);
    const nukerFilter = ref(true);
    const disablerFilter = ref(true);
    const escapeFilter = ref(true);
    const durableFilter = ref(true);
    const pusherFilter = ref(true);
    const initiatorFilter = ref(true);

    const showEliminated = ref(true);

    const dataPuckStateMap = shallowRef(
        new Map<number, GameDataPuckItemState>()
    )

    watch(
        () => gameStore.gameRoom?.dataPuckItems,
        (items) => {
            if (!items) return

            const map = new Map<number, GameDataPuckItemState>()
            for (const item of items) {
                map.set(item.itemId, item.state)
            }

            dataPuckStateMap.value = map
        },
        { immediate: true }
    )


    const enabledRoles = computed(() => {
        const roles: string[] = []

        if (carryFilter.value) roles.push("Carry")
        if (supportFilter.value) roles.push("Support")
        if (nukerFilter.value) roles.push("Nuker")
        if (disablerFilter.value) roles.push("Disabler")
        if (escapeFilter.value) roles.push("Escape")
        if (durableFilter.value) roles.push("Durable")
        if (pusherFilter.value) roles.push("Pusher")
        if (initiatorFilter.value) roles.push("Initiator")

        return roles
    })

    const heroes = computed(() => dataPuckStore.dota2Heroes)

    function getHeroState(heroId: number): GameDataPuckItemState {
        return dataPuckStateMap.value.get(heroId)
            ?? GameDataPuckItemState.None
    }

    const showHeroIds = computed(()=> gameStore.gameRoom?.dataPuckItems.map(x=>x.itemId))

    const loading = computed(()=>dataPuckStore.loading)
    const error = computed(()=>dataPuckStore.error)

    const heroTypes = computed(() => Object.keys(groupedHeroes.value).sort())

    const filteredHeroes = computed(() => {
        if (!heroes.value.length) return []
        let result = heroes.value
        if (showHeroIds.value) {
            result = result.filter(hero => showHeroIds.value!.includes(hero.id))
        }

        if (searchText.value.trim().length > 0) {
            const query = searchText.value.toLowerCase()
            result = result.filter(hero =>
                hero.localized_name.toLowerCase().includes(query)
            )
        }

        if(!rangedFilter.value){
            result = result.filter(hero => hero.attack_type != 'Ranged')
        }
        if(!meleeFilter.value){
            result = result.filter(hero => hero.attack_type != 'Melee')
        }

        if (enabledRoles.value.length > 0) {
            result = result.filter(hero =>
                hero.roles.some(role => enabledRoles.value.includes(role))
            )
        }

        if(!showEliminated.value){
            result = result.filter(hero => getHeroState(hero.id) != GameDataPuckItemState.Eliminated)
        }

        return result
    })

    const groupedHeroes = computed(() => {
        const grouped: Record<string, Dota2Hero[]> = {}
        filteredHeroes.value.forEach(hero => {
            if (!grouped[hero.primary_attr]) grouped[hero.primary_attr] = []
            grouped[hero.primary_attr].push(hero)
        })
        return grouped
    })

    async function toggleEliminated(id: number) {
        const hero = heroes.value.find(h => h.id === id)
        if (!hero) return
        const state = getHeroState(id);

        if (state === GameDataPuckItemState.Eliminated){
            await gameStore.setDataPuckItemState(id, GameDataPuckItemState.None)
        } else{
            await gameStore.setDataPuckItemState(id, GameDataPuckItemState.Eliminated)
        }
    }

    async function toggleSpySuspicion(id: number) {
        const hero = heroes.value.find(h => h.id === id)
        if (!hero) return
        const state = getHeroState(id);

        if (state === GameDataPuckItemState.Suspicious){
            await gameStore.setDataPuckItemState(id, GameDataPuckItemState.None)
        } else{
            await gameStore.setDataPuckItemState(id, GameDataPuckItemState.Suspicious)
        }
    }

    async function reset() {
        const needToResetState = heroes.value.some(
            x => getHeroState(x.id) !== GameDataPuckItemState.None
        )

        if (needToResetState){
            await gameStore.resetDataPuckItemStates();
        }

        searchText.value = ''

        rangedFilter.value = true;
        meleeFilter.value = true;

        carryFilter.value = true;
        supportFilter.value = true;
        nukerFilter.value = true;
        disablerFilter.value = true;
        escapeFilter.value = true;
        durableFilter.value = true;
        pusherFilter.value = true;
        initiatorFilter.value = true;

        showEliminated.value = true;
    }

    return {
        heroes,
        filteredHeroes,
        groupedHeroes,
        heroTypes,
        loading,
        error,
        toggleEliminated,
        toggleSpySuspicion,
        getHeroState,
        reset,

        searchText,

        rangedFilter,
        meleeFilter,

        carryFilter,
        supportFilter,
        nukerFilter,
        disablerFilter,
        escapeFilter,
        durableFilter,
        pusherFilter,
        initiatorFilter,

        showEliminated
    }
})
