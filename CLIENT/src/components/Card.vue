<script setup lang="ts">
import { ref, type Component } from 'vue';

const p = defineProps<{
    title?: string;
    sideTitle?: string;
    icon?: Component;
}>();

const expanded = ref<boolean>(true);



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
