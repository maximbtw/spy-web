import {createRouter, createWebHistory} from 'vue-router'
import {useAuthStore} from '../stores/authStore.ts'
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

router.beforeEach((to, _, next) => {
    const authStore = useAuthStore();
    const isAuthenticated = !!authStore.user;

    if (to.meta.requiresAuth && !isAuthenticated) {
        return next({ name: 'Login' });
    }

    if (to.name === 'Login' && isAuthenticated) {
        return next({ name: 'Games' });
    }

    next();
});

export default router

