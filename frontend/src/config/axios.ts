import axios, {AxiosInstance} from "axios";
import router from "./router.ts";
import {useAuthStore} from "../stores/authStore.ts";
import {useNotificationStore} from "../stores/notificationStore.ts";

const instance: AxiosInstance  = axios.create({
    baseURL: '/api',
    withCredentials: true,
    headers: {
        'Content-Type': 'application/json'
    }
});

instance.interceptors.response.use(
    (response) => response,
    async (error) => {
        const status = error.response?.status;
        const notificationStore = useNotificationStore();
        const authStore = useAuthStore();

        if (status === 401) {
            authStore.user = null;

            if (router.currentRoute.value.name !== 'Login') {
                await router.replace({ name: 'Login' });
            }
        }

        else if (status === 404) {
            if (router.currentRoute.value.name !== 'NotFound') {
                await router.push({ name: 'NotFound' });
            }
        }

        else if (status >= 500) {
            notificationStore.notify('Server error. Please try again later.', 'error');
        }

        else if (!error.response) {
            notificationStore.notify('Network error. Check your connection.', 'error');
        }

        return Promise.reject(error);
    }
);

export default instance;