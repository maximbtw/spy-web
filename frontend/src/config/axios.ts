import axios, {type AxiosInstance} from "axios"
import router from "./router.ts"
import {useAuthStore} from "../stores/authStore.ts"
import {reportError} from "../utils/reportError.ts"

const instance: AxiosInstance = axios.create({
    baseURL: '/api',
    withCredentials: true,
    headers: {'Content-Type': 'application/json'}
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
