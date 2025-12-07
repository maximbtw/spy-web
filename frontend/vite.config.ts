import {defineConfig} from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
    plugins: [vue()],
    server: {
        proxy: {
            '/hubs': {
                target: 'http://localhost:5144',
                ws: true,
                changeOrigin: true
            },
            '/api': {
                target: 'http://localhost:5144',
                changeOrigin: true,
                secure: false
            }
        },
        hmr: {
            host: 'localhost'
        }
    }
})


