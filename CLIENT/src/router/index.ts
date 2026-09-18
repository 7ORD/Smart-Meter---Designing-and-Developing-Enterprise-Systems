import { createMemoryHistory, createRouter } from "vue-router";

const routes = [
    {
        path: "/",
        component: () => import('../views/Home.vue')
    },
    {
        path: "/usage",
        component: () => import('../views/Usage.vue')
    },
    {
        path: "/bills",
        component: () => import('../views/Bills.vue')
    },
    {
        path: "/settings",
        component: () => import('../views/Settings.vue')
    }
]

export const router = createRouter({
    history: createMemoryHistory(),
    routes
});