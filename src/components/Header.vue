<script setup lang="ts">
import { ref } from 'vue';
import type { NavLinkInfo } from './nav/NavLink.vue';
import NavLink from './nav/NavLink.vue';
import IconHome from '../assets/IconHome.vue';
import IconChart from '../assets/IconChart.vue';
import IconBills from '../assets/IconBills.vue';
import IconSettings from '../assets/IconSettings.vue';
import IconElectric from '../assets/IconElectric.vue';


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
            label: "Settings",
            to: "/settings",
            icon: IconSettings
        }
    ]
);
</script>

<template>
    <div class="header flex flex-col w-full bg-header drop-shadow-md drop-shadow-black/50">

        <div class="pt-8 flex flex-row gap-3 my-auto px-8 text-white text-3xl">
            Smart Meter
        </div>

        <div class="flex flex-row px-8 pb-8 py-3 text-white gap-3">
            <NavLink v-for="link in navigationLinks" :link="link" />
        </div>
    </div>
</template>