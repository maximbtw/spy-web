import {defineStore} from 'pinia'
import {ref, computed} from 'vue'
import type {UserInfo} from '../types/api'
import AuthApi from "../api/accountApi.ts";

export const useAuthStore = defineStore('auth', () => {
    const user = ref<UserInfo | null>(null)
    const isLoading = ref(false)
    const isAuthenticatedState = ref(false)

    const isAuthenticated = computed(() => isAuthenticatedState.value && user.value != null)

    async function checkAuth(): Promise<boolean> {
        try {
            isLoading.value = true
            const response = await AuthApi.GetCurrentUser()
            user.value = response.data
            isAuthenticatedState.value = true
            return true
        } catch (error) {
            user.value = null
            isAuthenticatedState.value = false
            return false
        } finally {
            isLoading.value = false
        }
    }

    async function login(): Promise<void> {
        console.log("login")
        window.location.href = '/api/auth/login'
    }

    async function logout(): Promise<void> {
        try {
           await AuthApi.Logout()
           user.value = null
           isAuthenticatedState.value = false
           window.location.href = '/'
         } catch (error) {
           console.error('Logout error:', error)
           user.value = null
           isAuthenticatedState.value = false
         }
    }

    return {
        user,
        loading: isLoading,
        isAuthenticated,
        checkAuth,
        login,
        logout
    }
})

