import { defineConfig, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig(({ mode }) => {
    const env = loadEnv(mode, process.cwd());

    return {
        plugins: [vue()],
        server: {
            proxy: {
                '/hubs': {
                    target: env.VITE_API_URL,
                    ws: true,
                    changeOrigin: true
                },
                '/api': {
                    target: env.VITE_API_URL,
                    changeOrigin: true,
                    secure: false
                }
            },
            hmr: {
                host: 'localhost'
            }
        }
    }
})


