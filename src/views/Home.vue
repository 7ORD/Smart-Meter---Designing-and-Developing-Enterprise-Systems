<script setup lang="ts">
import CurrentUsageCard from '../components/cards/CurrentUsageCard.vue';
import DayUsageCard from '../components/cards/DayUsageCard.vue';
import LatestBillCard from '../components/cards/LatestBillCard.vue';

</script>

<template>
    <div class="grid grid-cols-2 px-8 py-8 gap-3">
        <DayUsageCard />

        <CurrentUsageCard class="col-start-1" />

        <LatestBillCard class="col-start-2" />
    </div>
</template>