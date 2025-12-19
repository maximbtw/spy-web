import {defineStore} from 'pinia'
import {ref} from 'vue'
import type {UserInfo} from '../types/api'
import AuthApi from "../api/authApi.ts";

export const useAuthStore = defineStore('auth', () => {
    const user = ref<UserInfo | null>(null)

    const loading = ref(false)
    const error = ref<string | null>(null)


    async function callExternalOperation<T>(action: () => Promise<T>): Promise<T | null> {
        loading.value = true;
        error.value = null
        try {
            return await action();
        }catch (err: any) {
            error.value = err.response?.data?.message
            //throw err
            return null
        }
        finally {
            loading.value = false;
        }
    }

    async function checkAuth(): Promise<boolean> {
        try {
            await callExternalOperation(async (): Promise<void> => {
                const response = await AuthApi.GetCurrentUser()
                user.value = response.data

            });

            return true
        }
        catch (err: any) {
            return false
        }
    }

    async function login(): Promise<void> {
        loading.value = true;
        window.location.href = '/api/auth/dev-login'
        loading.value = false;
    }

    async function logout(): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            await AuthApi.Logout()
            user.value = null
            window.location.href = '/'
        });
    }

    return {
        user,
        loading,
        checkAuth,
        login,
        logout
    }
})

