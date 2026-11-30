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
import { useMqttStore } from '../../stores/mqtt';

ChartJS.register(BarElement, CategoryScale, LinearScale, Tooltip);

const mqttStore = useMqttStore();
const dayLabel = new Intl.DateTimeFormat('en-GB', { day: 'numeric', month: 'short' });

function localDay(date: Date, offset = 0) {
    return new Date(date.getFullYear(), date.getMonth(), date.getDate() + offset);
}

const data = computed(() => {
    const closingReadings = new Map<number, number>();
    for (const reading of mqttStore.readingHistory) {
        closingReadings.set(localDay(new Date(reading.timestamp)).getTime(), reading.kwh);
    }

    const today = new Date();
    const days = Array.from({ length: 30 }, (_, index) => localDay(today, index - 29));
    const usage = days.map(day => {
        const previous = closingReadings.get(localDay(day, -1).getTime());
        const current = closingReadings.get(day.getTime());
        if (previous === undefined || current === undefined || current < previous) return null;

        return current - previous;
    });

    return {
        labels: days.map(day => dayLabel.format(day)),
        datasets: [{
            label: 'Daily usage',
            data: usage,
            backgroundColor: '#a78bfa',
            borderRadius: 4,
            maxBarThickness: 24,
        }],
    };
});

const hasDailyUsage = computed(() => data.value.datasets[0]?.data.some(usage => usage !== null));

const options: ChartOptions<'bar'> = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
        legend: { display: false },
        tooltip: {
            callbacks: {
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
    <div v-if="hasDailyUsage" class="h-44 w-full">
        <Bar :data="data" :options="options" aria-label="Daily electricity usage over the last 30 days" />
    </div>
    <p v-else class="py-4 text-sm text-muted">Daily usage appears once readings are available for consecutive days.</p>
</template>
