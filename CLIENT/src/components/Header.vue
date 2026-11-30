<script setup lang="ts">
import { ref } from 'vue';
import type { NavLinkInfo } from './nav/NavLink.vue';
import NavLink from './nav/NavLink.vue';
import IconElectric from '../assets/IconElectric.vue';
import IconHome from '../assets/IconHome.vue';
import IconChart from '../assets/IconChart.vue';
import IconBills from '../assets/IconBills.vue';
import IconSettings from '../assets/IconSettings.vue';

const p = withDefaults(defineProps<{
    showNavBar?: boolean;
}>(), {
    showNavBar: true
});

const navigationLinks = ref<NavLinkInfo[]>(
    [
        {
            label: "Home",
            to: "/",
            icon: IconHome
        },
        {
            label: "Usage",
            to: "/usage",
            icon: IconChart
        },
        {
            label: "Bills",
            to: "/bills",
            icon: IconBills
        },
        {
            label: "Status",
            to: "/settings",
            icon: IconSettings
        }
    ]
);
</script>

<template>
    <header class="shrink-0 border-b border-divider bg-panel">
        <div class="mx-auto flex max-w-5xl flex-wrap items-center justify-between gap-3 px-5 py-3 sm:px-8">
            <div class="flex items-center gap-3 text-xl font-bold tracking-tight">
                <span class="grid size-10 place-items-center rounded-xl border border-violet-400 bg-violet-800">
                    <IconElectric aria-hidden="true" class="size-6" />
                </span>
                Smart Meter
            </div>

            <nav v-if="p.showNavBar" aria-label="Dashboard" class="flex flex-wrap items-center gap-1">
                <NavLink v-for="link in navigationLinks" :key="link.to" :link="link" />
            </nav>
        </div>
    </header>
</template>
