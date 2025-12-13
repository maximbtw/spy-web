import {createApp} from 'vue'
import {createPinia} from 'pinia'
import router from './router'
import './style.css'
import App from './App.vue'

import 'vuetify/styles'
import {createVuetify} from 'vuetify'
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'

const app = createApp(App)
const pinia = createPinia()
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
                    'primary-darken-1': '#B12E36',
                    secondary: '#242424',
                    error: '#CF6679',
                    info: '#2196F3',
                    success: '#4CAF50',
                    warning: '#FB8C00',
                    'on-surface': '#d0d0d0',
                    'on-background': '#a8a8a8',
                },
            },
        }
    }
})

app.use(pinia)
app.use(router)
app.use(vuetify)
app.mount('#app')


