<script setup lang="ts">
import Header from '../components/Header.vue';
import Footer from '../components/Footer.vue';
</script>

<template>
    <div class="flex h-full flex-col bg-app text-app-text">
        <Header />
        <main class="min-h-0 flex-1 overflow-y-auto">
            <div class="mx-auto max-w-5xl px-5 py-5 sm:px-8">
                <slot name="content" />
            </div>
        </main>
        <Footer />
    </div>
</template>
