
import type { DefineComponent } from 'vue'

declare module '*.vue' {
    const component: DefineComponent<{}, {}, any>
    export default component
}

declare module '@vue/runtime-core' {
    interface ComponentCustomProperties {
        $t: (key: string, ...args: any[]) => string;
        $i18n: any;
        $n: (value: number, ...args: any[]) => string;
        $d: (value: Date | number, ...args: any[]) => string;
    }
}

export {}