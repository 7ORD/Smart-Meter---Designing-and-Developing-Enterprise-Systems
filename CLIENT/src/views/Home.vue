<script setup lang="ts">
import Card from '../components/Card.vue';
import CurrentUsageCard from '../components/cards/CurrentUsageCard.vue';
import MonthlyUsageCard from '../components/cards/MonthlyUsageCard.vue';
import LatestBillCard from '../components/cards/LatestBillCard.vue';
import { useMqttStore } from '../stores/mqtt.ts';

const mqttStore = useMqttStore();
</script>

<template>
    <div class="space-y-4">
        <h1 class="text-3xl font-bold tracking-tight">Welcome!</h1>

        <div class="grid gap-3 sm:grid-cols-2">
            <CurrentUsageCard />
            <LatestBillCard />
            <MonthlyUsageCard class="sm:col-span-2" />
            <Card class="text-sm sm:col-span-2" side-title="Last Reading">
                <span class="tabular-nums">{{ mqttStore.lastReadingTime }}</span>
            </Card>
        </div>
    </div>
</template>
