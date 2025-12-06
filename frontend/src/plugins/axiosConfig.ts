import axios, {AxiosInstance} from 'axios';
import router from "../router";

const instance: AxiosInstance = axios.create({
    baseURL: '/api',
})

instance.interceptors.response.use(
    response => response,
    error => {
        const status = error.response?.status;

        if (status === 401) {
            router.push('/login');
        } else if (status === 404) {
            router.push('/not-found');
        }

        return Promise.reject(error);
    }
);

export default instance