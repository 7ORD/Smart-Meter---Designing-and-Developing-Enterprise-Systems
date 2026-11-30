import type { RouteRecordRaw } from "vue-router";
import { createMemoryHistory, createRouter } from "vue-router";

declare module "vue-router" {
    interface RouteMeta {
        layout: "dashboard" | "login";
    }
}

const routes: RouteRecordRaw[] = [
    {
        path: "/",
        component: () => import('../views/Home.vue'),
        meta: {
            layout: "dashboard",
        }
    },
    {
        path: "/login",
        component: () => import("../views/Login.vue"),
        meta: {
            layout: "login",
        }
    },
    {
        path: "/usage",
        component: () => import('../views/Usage.vue'),
        meta: {
            layout: "dashboard",
        }
    },
    {
        path: "/bills",
        component: () => import('../views/Bills.vue'),
        meta: {
            layout: "dashboard",
        }
    },
    {
        path: "/settings",
        component: () => import('../views/Status.vue'),
        meta: {
            layout: "dashboard",
        }
    }
]

export const router = createRouter({
    history: createMemoryHistory(),
    routes
});
