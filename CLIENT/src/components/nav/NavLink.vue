<script setup lang="ts">
import type { Component } from 'vue';

defineProps<{ link: NavLinkInfo }>();

export type NavLinkInfo = {
    label: string;
    to: string;
    icon?: Component;
};
</script>

<template>
    <RouterLink :to="link.to"
        class="flex items-center gap-2 rounded-lg px-3 py-2 text-sm font-semibold text-muted transition-colors hover:bg-violet-400/10 hover:text-app-text focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-violet-400"
        exact-active-class="bg-violet-800 text-white">
        <component :is="link.icon" v-if="link.icon" aria-hidden="true" class="size-4" />
        {{ link.label }}
    </RouterLink>
</template>
