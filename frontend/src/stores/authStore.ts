import {defineStore} from 'pinia'
import {ref} from 'vue'
import type {UserInfo} from '../types/api'
import AuthApi from "../api/authApi.ts";
import router from "../config/router.ts";
import {useLoadingStore} from "./loadingStore.ts";

export const useAuthStore = defineStore('auth', () => {
    const user = ref<UserInfo | null>(null)

    const loadingStore = useLoadingStore()

    async function callExternalOperation<T>(action: () => Promise<T>): Promise<T | null> {
        loadingStore.start('auth')
        try {
            return await action();
        }catch (err: any) {
            return null
        }
        finally {
            loadingStore.stop('auth')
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

    const isDev = import.meta.env.VITE_AUTH_TYPE === 'dev';

    async function login(): Promise<void> {
        await callExternalOperation(async (): Promise<void> => {
            const authEndpoint = isDev ? '/api/auth/dev-login' : '/api/auth/login';
            const returnPath = '/games';

            console.log(`${authEndpoint}?returnPath=${encodeURIComponent(returnPath)}`)
            window.location.href = `${authEndpoint}?returnPath=${encodeURIComponent(returnPath)}`;
        });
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
        checkAuth,
        login,
        logout
    }
})

