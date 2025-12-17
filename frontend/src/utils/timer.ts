import {computed, ref, watch, type ComputedRef, type Ref} from "vue";

export class CountdownTimer {
    private interval: number | null = null

    public readonly leftSeconds: Ref<number> = ref(0)

    public readonly totalSeconds: ComputedRef<number>

    constructor(
        private readonly getStart: () => string | Date | null | undefined,
        private readonly getDurationSec: () => number,
    ) {
        this.totalSeconds = computed(() => this.getDurationSec() ?? 0)
    }

    private update = () => {
        const startedAt = this.getStart()
        if (!startedAt) {
            this.leftSeconds.value = 0
            return
        }

        const start = new Date(startedAt).getTime()
        const now = Date.now()
        const passed = (now - start) / 1000
        const duration = this.getDurationSec()
        this.leftSeconds.value = Math.max(duration - passed, 0)
    }

    public stop() {
        if (this.interval) clearInterval(this.interval)
        this.interval = null
    }

    public watchSource<T>(source: Ref<T> | ComputedRef<T>) {
        watch(
            source,
            (_newVal, _oldVal, onCleanup) => {
                this.stop()
                if (this.getStart()) {
                    this.update()
                    this.interval = window.setInterval(this.update, 1000)
                    onCleanup(() => this.stop())
                } else {
                    this.leftSeconds.value = 0
                }
            },
            {immediate: true}
        )
    }
}
