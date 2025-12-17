import {createRouter, createWebHistory} from 'vue-router'
import {useAuthStore} from '../stores/authStore.ts'
import type {RouteLocationNormalized, NavigationGuardNext} from 'vue-router'
import LoginView from "../views/LoginView.vue";
import HomeView from "../views/HomeView.vue";
import GameView from "../views/GameView.vue";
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
            path: '/games',
            name: 'Games',
            component: HomeView,
            meta: {requiresAuth: true}
        },
        {
            path: '/game/:id',
            name: 'Game',
            component: GameView,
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
        if (!authStore.user) {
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

