<script setup lang="ts">
import CurrentUsageCard from '../components/cards/CurrentUsageCard.vue';
import MonthlyUsageCard from '../components/cards/MonthlyUsageCard.vue';
</script>

<template>
    <div class="space-y-4">
        <h1 class="text-3xl font-bold tracking-tight">Usage</h1>
        <MonthlyUsageCard />
        <CurrentUsageCard />
    </div>
</template>
