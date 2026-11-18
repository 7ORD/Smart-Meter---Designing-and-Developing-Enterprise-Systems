<script setup lang="ts">
import Card from '../components/Card.vue';
import CurrentUsageCard from '../components/cards/CurrentUsageCard.vue';
import DayUsageCard from '../components/cards/DayUsageCard.vue';
import LatestBillCard from '../components/cards/LatestBillCard.vue';

</script>

<template>
    <div class="grid grid-cols-2 p-8 gap-3">
        <DayUsageCard />

        <CurrentUsageCard class="col-start-1" />

        <LatestBillCard class="col-start-2" />

        <Card class="col-span-2" side-title="Last Reading:">
            {{ new Date().toLocaleDateString() }} - {{ new Date().toLocaleTimeString() }}
        </Card>
    </div>
</template>
