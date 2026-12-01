<script setup lang="ts">
import IconElectric from '../assets/IconElectric.vue';
import { version } from "../../package.json";
</script>

<template>
    <footer class="shrink-0 border-t border-divider text-sm text-muted">
        <div
            class="mx-auto flex min-h-14 max-w-5xl flex-wrap items-center justify-between gap-x-4 gap-y-2 px-5 py-3 sm:px-8">
            <span class="flex items-center gap-2">
                <IconElectric aria-hidden="true" class="size-5" />
                Smart Meter v{{ version }}
            </span>
            <span>Designing and Developing Enterprise Systems</span>
        </div>
    </footer>
</template>
