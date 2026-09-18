<script setup lang="ts">
import IconChart from '../../assets/IconChart.vue';
import Card from '../Card.vue';
import UsageChart from '../charts/UsageChart.vue';

</script>

<template>
    <Card title="Today's Usage" :icon="IconChart" class=" col-span-2">
        <div class="flex flex-row gap-1">
            <UsageChart />
        </div>
    </Card>
</template>