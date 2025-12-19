import {defineStore} from 'pinia'
import {ref} from 'vue'
import type {UserInfo} from '../types/api'
import AuthApi from "../api/authApi.ts";
import router from "../config/router.ts";
import {useNotificationStore} from "./notificationStore.ts";

export const useAuthStore = defineStore('auth', () => {
    const user = ref<UserInfo | null>(null)
    const loading = ref(false)

    const notificationStore= useNotificationStore()

    async function callExternalOperation<T>(action: () => Promise<T>): Promise<T | null> {
        loading.value = true;
        try {
            return await action();
        }catch (err: any) {
            notificationStore.notify(err.response?.data?.message, 'error')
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
            await router.push({ name: 'Login' })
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

