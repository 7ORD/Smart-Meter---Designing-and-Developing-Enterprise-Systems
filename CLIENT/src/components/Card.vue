<script setup lang="ts">
import { ref, type Component } from 'vue';
import IconChevronUp from '../assets/IconChevronUp.vue';
import IconChevronDown from '../assets/IconChevronDown.vue';

const p = defineProps<{
    title?: string;
    sideTitle?: string;
    icon?: Component;
}>();

const expanded = ref<boolean>(true);

function beforeEnter(el: Element) {
    const element = el as HTMLElement;
    element.style.height = '0';
}

function enter(el: Element) {
    const element = el as HTMLElement;

    void element.offsetHeight;
    element.style.height = `${element.scrollHeight}px`;
}

function afterEnter(el: Element) {
    const element = el as HTMLElement;
    element.style.height = 'auto';
}

function beforeLeave(el: Element) {
    const element = el as HTMLElement;
    element.style.height = `${element.scrollHeight}px`;
}

function leave(el: Element) {
    const element = el as HTMLElement;

    void element.offsetHeight;
    element.style.height = '0';
}


</script>

<template>
    <div class="flex min-w-0 rounded-2xl border border-panel-edge bg-panel shadow-lg shadow-black/10"
        :class="p.sideTitle && !p.title ? 'items-center' : 'flex-col'">
        <component :is="p.title ? 'button' : 'div'" v-if="p.title || p.sideTitle" :type="p.title ? 'button' : undefined"
            :aria-expanded="p.title ? expanded : undefined"
            class="flex items-center gap-2.5 rounded-2xl px-4 py-3 text-left text-sm font-semibold"
            @click="p.title && (expanded = !expanded)">
            <component :is="p.icon" v-if="p.icon" aria-hidden="true" class="size-5 text-violet-300" />
            {{ p.title || p.sideTitle }}

        </component>

        <div class="min-w-0 flex-1 overflow-hidden">
            <div class="px-4 py-3" :class="p.title ? 'border-t border-divider' : ''">
                <slot />
            </div>
        </div>
    </div>
</template>
