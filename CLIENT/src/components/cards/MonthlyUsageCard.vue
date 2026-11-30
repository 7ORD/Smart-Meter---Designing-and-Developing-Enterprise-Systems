<script setup lang="ts">
import IconChart from '../../assets/IconChart.vue';
import Card from '../Card.vue';
import UsageChart from '../charts/UsageChart.vue';

</script>

<template>
    <Card title="Monthly Usage" :icon="IconChart">
        <UsageChart />
    </Card>
</template>