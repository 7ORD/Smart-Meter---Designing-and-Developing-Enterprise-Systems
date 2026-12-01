<script setup lang="ts">
import { computed } from 'vue';
import Card from '../components/Card.vue';
import LatestBillCard from '../components/cards/LatestBillCard.vue';
import { monthlyUsage } from '../lib/monthlyUsage';
import { useMqttStore } from '../stores/mqtt';

const mqttStore = useMqttStore();
const months = computed(() => monthlyUsage(mqttStore.readingHistory).reverse());
const energy = new Intl.NumberFormat('en-GB', { maximumFractionDigits: 2 });
</script>

<template>
    <div class="space-y-4">
        <h1 class="text-3xl font-bold tracking-tight">Bills</h1>
        <LatestBillCard />
        <Card title="Monthly Usage History">
            <table v-if="months.length" aria-label="Monthly usage history" class="w-full text-sm">
                <thead class="text-left text-muted">
                    <tr>
                        <th scope="col" class="py-2 pr-3">Month</th>
                        <th scope="col" class="py-2 pr-3">Reading period</th>
                        <th scope="col" class="py-2 text-right">Usage</th>
                    </tr>
                </thead>
                <tbody>
                    <tr v-for="month in months" :key="month.month" class="border-t border-divider">
                        <th scope="row" class="py-2 pr-3 text-left font-medium">{{ month.label }}</th>
                        <td class="py-2 pr-3 text-muted">{{ month.period ?? '—' }}</td>
                        <td class="py-2 text-right tabular-nums">
                            {{ month.kwh === null ? 'Unavailable' : `${energy.format(month.kwh)} kWh` }}
                        </td>
                    </tr>
                </tbody>
            </table>
            <p v-else class="text-sm text-muted">No reading history received yet.</p>
        </Card>
    </div>
</template>
