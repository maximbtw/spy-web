import {defineStore} from 'pinia'
import {ref} from 'vue'
import type {UserInfo} from '../types/api'
import AuthApi from "../api/authApi.ts"
import router from "../config/router.ts"
import {useLoadingStore} from "./loadingStore.ts"
import {reportError} from "../utils/reportError.ts"

export const useAuthStore = defineStore('auth', () => {
    const user = ref<UserInfo | null>(null)
    const loadingStore = useLoadingStore()

    async function callExternalOperation(action: () => Promise<void>): Promise<boolean> {
        loadingStore.start('auth')
        try {
            await action()
            return true
        } catch (error: unknown) {
            reportError(error)
            return false
        } finally {
            loadingStore.stop('auth')
        }
    }

    async function checkAuth(): Promise<boolean> {
        const success = await callExternalOperation(async () => {
            const response = await AuthApi.GetCurrentUser()
            user.value = response.data
        })
        if (!success) user.value = null
        return success
    }

    const isDev = import.meta.env.VITE_AUTH_TYPE === 'dev'

    async function login(): Promise<boolean> {
        return await callExternalOperation(async () => {
            const authEndpoint = isDev ? '/api/auth/dev-login' : '/api/auth/login'
            window.location.href = `${authEndpoint}?returnPath=${encodeURIComponent('/games')}`
        })
    }

    async function logout(): Promise<boolean> {
        return await callExternalOperation(async () => {
            await AuthApi.Logout()
            user.value = null
            await router.push({name: 'Login'})
        })
    }

    return {user, checkAuth, login, logout}
})
