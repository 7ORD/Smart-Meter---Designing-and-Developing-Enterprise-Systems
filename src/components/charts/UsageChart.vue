<script setup lang="ts">
import {
    Chart as ChartJS,
    TimeScale,
    LinearScale,
    PointElement,
    LineElement,
    Filler,
    Tooltip,
    Legend,
    type ChartOptions,
} from "chart.js"; import { Line } from 'vue-chartjs';
import 'chartjs-adapter-date-fns';

ChartJS.register(
    TimeScale,
    LinearScale,
    PointElement,
    LineElement,
    Filler,
    Tooltip,
    Legend
);

const now = new Date();

const consumption = Array.from({ length: 7 }, (_, i) => {
    const date = new Date(now);

    date.setHours(now.getHours() - 6 + i);
    date.setMinutes(0);
    date.setSeconds(0);
    date.setMilliseconds(0);

    return {
        x: date.getTime(),
        y: Math.random() * (3.1 - 1.0) + 1.0
    };
});

consumption.push({
    x: now.getTime(),
    y: Math.random() * (3.1 - 1.0) + 1.0
});


const data = {
    datasets: [
        {
            label: 'Energy Consumption',
            data: consumption,
            borderWidth: 2,
            pointRadius: 1,
            pointHoverRadius: 5,
            tension: 0,
            borderColor: '#5F34FF',
        },
    ],
};

const options: ChartOptions<'line'> = {
    responsive: true,
    maintainAspectRatio: false,

    interaction: {
        intersect: false,
        mode: 'index' as const,
    },

    plugins: {
        legend: {
            display: false,
        },

        tooltip: {
            callbacks: {
                label: (context: any) => {
                    return ` ${context.parsed.y.toFixed(2)} kWh`;
                },
            },
        },
    },

    scales: {
        x: {
            type: 'time',
            time: {
                unit: 'hour',

                displayFormats: {
                    hour: 'HH:mm',
                },
            },

            grid: {
                display: false,
            },
            ticks: {
                maxTicksLimit: 12,
            },
        },

        y: {
            beginAtZero: true,

            title: {
                display: true,
                text: 'kWh',
            },

            grid: {
                color: '#5F34FF1d',
            },
        },
    },
};
</script>

<template>
    <div class="w-full h-52">
        <Line :data="data" :options="options" />
    </div>
</template>