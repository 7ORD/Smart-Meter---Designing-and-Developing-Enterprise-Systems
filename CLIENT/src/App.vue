<script setup lang="ts">
import Footer from './components/Footer.vue';
import Header from './components/Header.vue';
</script>

<template>
  <div class=" h-screen overflow-hidden overscroll-none">
    <Header />
    <RouterView />
    <Footer class="" />
  </div>
</template>
