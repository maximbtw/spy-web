import {createApp} from 'vue'
import {createPinia} from 'pinia'
import router from './config/router.ts'
import './style.css'
import App from './App.vue'

import {createVuetify} from 'vuetify'
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'
import i18n from './config/i18n'

const vuetify = createVuetify({
    components,
    directives,
    theme: {
        defaultTheme: 'dark',
        themes: {
            dark: {
                dark: true,
                colors: {
                    background: '#1a1a1a',
                    surface: '#2d2d2d',
                    primary: '#D94A53',
                    secondary: '#333333',
                    error: '#B12E36',
                    info: '#2196F3',
                    success: '#4CAF50',
                    warning: '#FB8C00',

                    'primary-darken-1': '#B12E36',
                    'on-primary': '#d0d0d0',

                    'on-secondary': '#d0d0d0',

                    'surface-darken-1': '#1f1f1f',
                    'on-surface': '#d0d0d0',

                    'background-darken-1': '#242424',
                    'background-darken-2': '#2a2a2a',
                    'on-background': '#a8a8a8',

                    'border': '#4a4a4a',
                    'title': '#d0d0d0',
                    'subtitle': '#a8a8a8',
                },
            },
        }
    }
})

import 'vuetify/styles'
import {useAuthStore} from "./stores/authStore.ts";

async function bootstrap() {
    const app = createApp(App);
    const pinia = createPinia();
    app.use(pinia);

    const authStore = useAuthStore();

    await authStore.checkAuth();

    app.use(router);
    app.use(vuetify);
    app.use(i18n);
    app.mount('#app');
}

await bootstrap()