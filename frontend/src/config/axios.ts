import axios, {type AxiosInstance} from "axios"
import router from "./router.ts"
import {useAuthStore} from "../stores/authStore.ts"
import i18n from "./i18n"
import {reportError} from "../utils/reportError.ts"

const instance: AxiosInstance = axios.create({
    baseURL: '/api',
    withCredentials: true,
    headers: {'Content-Type': 'application/json'}
})

instance.interceptors.request.use(config => {
    config.headers.set('Accept-Language', i18n.global.locale.value)
    return config
})

instance.interceptors.response.use(
    response => response,
    async error => {
        const status = error.response?.status
        if (status === 401) {
            useAuthStore().user = null
            if (router.currentRoute.value.name !== 'Login') {
                await router.replace({name: 'Login'})
            }
        } else {
            reportError(error)
        }
        return Promise.reject(error)
    }
)

export default instance
