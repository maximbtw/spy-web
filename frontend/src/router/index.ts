import {createRouter, createWebHistory} from 'vue-router'
import {useAuthStore} from '../stores/authStore.ts'
import type {RouteLocationNormalized, NavigationGuardNext} from 'vue-router'
import LoginView from "../views/LoginView.vue";
import RoomsView from "../views/RoomsView.vue";
import RoomView from "../views/RoomView.vue";
import NotFoundView from "../views/NotFoundView.vue";

declare module 'vue-router' {
    interface RouteMeta {
        requiresAuth?: boolean
    }
}

const router = createRouter({
    history: createWebHistory(),
    routes: [
        {
            path: '/',
            name: 'Login',
            component: LoginView,
            meta: {requiresAuth: false}
        },
        {
            path: '/rooms',
            name: 'Rooms',
            component: RoomsView,
            meta: {requiresAuth: true}
        },
        {
            path: '/room/:id',
            name: 'Room',
            component: RoomView,
            meta: {requiresAuth: true}
        },
        {
            path: '/:pathMatch(.*)*',
            name: 'NotFound',
            component: NotFoundView,
            meta: {requiresAuth: false}
        },
    ]
})

router.beforeEach(async (to: RouteLocationNormalized, from: RouteLocationNormalized, next: NavigationGuardNext) => {
    const authStore = useAuthStore()
    if (to.meta.requiresAuth) {
        if (!authStore.isAuthenticated) {
            const isAuth = await authStore.checkAuth()
            if (!isAuth) {
                next('/')
                return
            }
        }
    }

    next()
})

export default router

