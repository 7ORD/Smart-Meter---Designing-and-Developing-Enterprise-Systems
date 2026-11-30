<script setup lang="ts">
import IconElectric from '../assets/IconElectric.vue';
import Footer from '../components/Footer.vue';
</script>

<template>
    <div class="h-full overflow-y-auto bg-app text-app-text">
        <div class="flex min-h-full flex-col">
            <main class="mx-auto flex w-full max-w-[32.5rem] flex-1 flex-col justify-center gap-7 px-4 py-7">
                <header class="text-center">
                    <div
                        class="mx-auto mb-2 grid size-15 place-items-center rounded-2xl border-2 border-violet-400 bg-violet-800">
                        <IconElectric aria-hidden="true" class="size-9" />
                    </div>
                    <h1 class="text-3xl font-bold tracking-tight sm:text-4xl">Smart Meter</h1>
                    <p class="mt-1 text-base text-muted sm:text-lg">Meter Reading &amp; Management</p>
                </header>

                <slot name="content" />
            </main>

            <Footer />
        </div>
    </div>
</template>
