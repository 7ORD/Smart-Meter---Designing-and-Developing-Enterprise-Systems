<script setup lang="ts">
import { computed, type Component } from 'vue';
import { router } from '../../router';

const p = defineProps<{
    link: NavLinkInfo
}>();

export type NavLinkInfo = {
    label: string,
    to: string
    icon?: Component
}

const isCurrentRoute = computed(() =>
    router.currentRoute.value.path === p.link.to
);
</script>

<template>
    <button @click="router.push(p.link.to)"
        class="flex flex-row gap-3 py-3 px-5 rounded-full hover:bg-white/20 duration-200 cursor-pointer"
        :class="isCurrentRoute ? 'bg-white/30' : 'bg-white/10'">
        <component v-if="p.link.icon" :is="p.link.icon" class="my-auto" />
        {{ p.link.label }}
    </button>
</template>