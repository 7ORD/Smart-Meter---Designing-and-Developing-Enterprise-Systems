<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref } from 'vue';
import IconElectric from '../../assets/IconElectric.vue';
import { monthlyUsage } from '../../lib/monthlyUsage';
import { useMqttStore } from '../../stores/mqtt';
import Card from '../Card.vue';

const mqttStore = useMqttStore();
const now = ref(new Date());
let clock: ReturnType<typeof setInterval> | undefined;

onMounted(() => {
    clock = setInterval(() => { now.value = new Date(); }, 30_000);
});
onUnmounted(() => clearInterval(clock));

const usage = computed(() => {
    const month = now.value.getFullYear() * 12 + now.value.getMonth();
    const latest = monthlyUsage(mqttStore.readingHistory).at(-1);
    return latest?.month === month ? latest.kwh : null;
});
</script>

<template>
    <Card title="Current Consumption" :icon="IconElectric">
        <dl class="tabular-nums">
            <dt class="text-sm text-muted">This month</dt>
            <dd v-if="usage !== null" class="text-2xl font-semibold tracking-tight">
                {{ usage.toFixed(2) }} <span class="text-sm font-normal text-muted">kWh</span>
            </dd>
            <dd v-else class="mt-1 text-sm text-muted">Insufficient readings</dd>
        </dl>
    </Card>
</template>
