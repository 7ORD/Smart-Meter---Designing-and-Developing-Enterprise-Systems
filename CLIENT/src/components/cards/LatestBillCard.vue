<script setup lang="ts">
import IconBills from '../../assets/IconBills.vue';
import { useMqttStore } from '../../stores/mqtt';
import Card from '../Card.vue';

const mqttStore = useMqttStore();
const currency = new Intl.NumberFormat('en-GB', { style: 'currency', currency: 'GBP' });
const billDate = new Intl.DateTimeFormat('en-GB', { dateStyle: 'medium', timeStyle: 'short' });
</script>

<template>
    <Card title="Latest Bill" :icon="IconBills">
        <div aria-live="polite">
            <div v-if="mqttStore.latestBill" class="space-y-1 tabular-nums">
                <p class="text-3xl font-semibold tracking-tight">
                    {{ currency.format(mqttStore.latestBill.priceToPay) }}
                </p>
                <time :datetime="mqttStore.latestBill.timestamp" class="block text-sm text-muted">
                    {{ billDate.format(new Date(mqttStore.latestBill.timestamp)) }}
                </time>
            </div>
            <p v-else class="text-sm text-muted">No bill received yet.</p>
        </div>
    </Card>
</template>
