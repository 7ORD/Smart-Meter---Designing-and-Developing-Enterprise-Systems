<script setup lang="ts">
import { computed } from 'vue';
import {
    Chart as ChartJS,
    BarElement,
    CategoryScale,
    LinearScale,
    Tooltip,
    type ChartOptions,
} from 'chart.js';
import { Bar } from 'vue-chartjs';
import { monthlyUsage } from '../../lib/monthlyUsage';
import { useMqttStore } from '../../stores/mqtt';

ChartJS.register(BarElement, CategoryScale, LinearScale, Tooltip);

const mqttStore = useMqttStore();
const months = computed(() => monthlyUsage(mqttStore.readingHistory));
const hasMonthlyUsage = computed(() => months.value.some(month => month.kwh !== null));

const data = computed(() => ({
    labels: months.value.map(month => month.label),
    datasets: [{
        label: 'Monthly usage',
        data: months.value.map(month => month.kwh),
        backgroundColor: '#a78bfa',
        borderRadius: 4,
        maxBarThickness: 24,
    }],
}));

const options: ChartOptions<'bar'> = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
        legend: { display: false },
        tooltip: {
            callbacks: {
                afterLabel: ({ dataIndex }) => months.value[dataIndex]?.period ?? '',
                label: ({ parsed }) => `${parsed.y?.toFixed(2)} kWh`,
            },
        },
    },
    scales: {
        x: {
            grid: { display: false },
            ticks: { maxTicksLimit: 8, color: '#c5bddf' },
        },
        y: {
            beginAtZero: true,
            ticks: { color: '#c5bddf' },
            title: { display: true, text: 'kWh', color: '#c5bddf' },
            grid: { color: '#393456' },
        },
    },
};
</script>

<template>
    <div v-if="hasMonthlyUsage" class="h-44 w-full">
        <Bar :data="data" :options="options" aria-label="Monthly electricity usage for the latest 20 reading months" />
    </div>
    <p v-else class="py-4 text-sm text-muted">Monthly usage appears once readings are available for consecutive months.</p>
</template>
