<script setup lang="ts">
import { ref } from 'vue';
import type { NavLinkInfo } from './nav/NavLink.vue';
import NavLink from './nav/NavLink.vue';
import IconHome from '../assets/IconHome.vue';
import IconChart from '../assets/IconChart.vue';
import IconBills from '../assets/IconBills.vue';
import IconSettings from '../assets/IconSettings.vue';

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
    <div class="header flex flex-row w- py-4 bg-header drop-shadow-md drop-shadow-black/50">

        <div class="flex flex-row gap-3 px-8 text-white text-3xl my-auto">
            Smart Meter
        </div>

        <div class="flex flex-row px-8 text-white gap-3 ml-auto my-auto">
            <NavLink v-for="link in navigationLinks" :link="link" />
        </div>
    </div>
</template>