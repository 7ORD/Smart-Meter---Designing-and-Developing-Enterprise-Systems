<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref } from 'vue';
import IconElectric from '../../assets/IconElectric.vue';
import { useMqttStore } from '../../stores/mqtt.ts';
import Card from '../Card.vue';

const mqttStore = useMqttStore();
const now = ref(new Date());
let clock: ReturnType<typeof setInterval> | undefined;

onMounted(() => {
    clock = setInterval(() => { now.value = new Date(); }, 30_000);
});
onUnmounted(() => clearInterval(clock));

function consumptionSince(start: Date, end: number) {
    const startTime = start.getTime();
    const previousDay = new Date(start.getFullYear(), start.getMonth(), start.getDate() - 1);
    const readings = mqttStore.readingHistory.filter(reading =>
        reading.timestamp >= previousDay.getTime() && reading.timestamp <= end);
    const todayReadings = readings.filter(reading => reading.timestamp >= startTime);
    const latest = todayReadings.at(-1);
    if (!latest) return null;

    // If yesterday's closing reading is missing, measure from today's first reading.
    const baseline = readings.filter(reading => reading.timestamp <= startTime).at(-1) ?? todayReadings[0];
    if (!baseline) return null;
    let previous = baseline.kwh;
    for (const reading of readings.slice(readings.indexOf(baseline) + 1)) {
        if (reading.kwh < previous) return null;
        previous = reading.kwh;
    }
    return latest.kwh - baseline.kwh;
}

const periods = computed(() => {
    const date = now.value;
    const year = date.getFullYear();
    const month = date.getMonth();
    return [
        { label: 'Today', kwh: consumptionSince(new Date(year, month, date.getDate()), Date.now()) },
        { label: 'This Month', kwh: mqttStore.lastReading },
    ];
});
</script>

<template>
    <Card title="Current Consumption" :icon="IconElectric">
        <dl class="grid grid-cols-2 gap-3 tabular-nums">
            <div v-for="period in periods" :key="period.label">
                <dt class="text-sm text-muted">{{ period.label }}</dt>
                <dd v-if="period.kwh !== null" class="text-2xl font-semibold tracking-tight">
                    {{ period.kwh.toFixed(2) }} <span class="text-sm font-normal text-muted">kWh</span>
                </dd>
                <dd v-else class="mt-1 text-sm text-muted">Insufficient readings</dd>
            </div>
        </dl>
    </Card>
</template>
