import {computed, ref, watch, type ComputedRef, type Ref} from "vue";

function formatTime(sec: number) {
    const total = Math.floor(sec)
    const minutes = Math.floor(total / 60)
    const seconds = total % 60
    return `${minutes}:${seconds.toString().padStart(2, '0')}`
}

export class CountdownTimer {
    private interval: number | null = null

    public readonly timeLeft: Ref<number> = ref(0)

    public readonly formattedLeft: ComputedRef<string>
    public readonly formattedTotal: ComputedRef<string>
    public readonly totalSeconds: ComputedRef<number>

    constructor(
        private readonly getStart: () => string | Date | null | undefined,
        private readonly getDurationSec: () => number,
    ) {
        this.formattedLeft = computed(() => formatTime(this.timeLeft.value))
        this.formattedTotal = computed(() => formatTime(this.getDurationSec() ?? 0))
        this.totalSeconds = computed(() => this.getDurationSec() ?? 0)
    }

    private update = () => {
        const startedAt = this.getStart()
        if (!startedAt) {
            this.timeLeft.value = 0
            return
        }

        const start = new Date(startedAt).getTime()
        const now = Date.now()
        const passed = (now - start) / 1000
        const duration = this.getDurationSec()
        this.timeLeft.value = Math.max(duration - passed, 0)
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
                    this.timeLeft.value = 0
                }
            },
            {immediate: true}
        )
    }
}
