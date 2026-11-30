<script setup lang="ts">
import Card from '../components/Card.vue';
import { useMqttStore } from '../stores/mqtt';

const mqttStore = useMqttStore();

</script>

<template>
    <div class="space-y-4">
        <h1 class="text-3xl font-bold tracking-tight">Status</h1>

        <Card>
            <dl class="divide-y divide-divider text-sm">
                <div class="flex flex-wrap justify-between gap-2 py-3">
                    <dt class="font-semibold text-muted">Server connection</dt>
                    <dd class="capitalize text-violet-200">{{ mqttStore.client.status.state }}</dd>
                </div>
                <div v-if="mqttStore.clientId" class="flex flex-wrap justify-between gap-2 py-3">
                    <dt class="font-semibold text-muted">Meter ID</dt>
                    <dd class="break-all">{{ mqttStore.clientId }}</dd>
                </div>
                <div class="flex flex-wrap justify-between gap-2 py-3">
                    <dt class="font-semibold text-muted">Debug Mode (Only for testing)</dt>
                    <dd class="break-all"><input type="checkbox" v-model="mqttStore.debugMode" class="size-5" /></dd>
                </div>
                <div v-if="mqttStore.debugMode" class="flex flex-wrap justify-between gap-2 py-3">
                    <dt class="font-semibold text-muted"><label for="reading-interval">Reading Interval (seconds)</label></dt>
                    <dd class="break-all"><input id="reading-interval" type="number" min="1" step="1"
                            :max="mqttStore.maxReadingInterval" v-model.number="mqttStore.readingInterval"
                            class="bg-white/70 p-1 rounded-lg text-black" /></dd>
                </div>
                <div v-if="mqttStore.debugMode" class="flex flex-wrap justify-between gap-2 py-3">
                    <dt class="font-semibold text-muted">Test Reading</dt>
                    <dd class="break-all"><button @click="mqttStore.submitReading" class="cursor-pointer">Send test
                            reading</button></dd>
                </div>
            </dl>
        </Card>
    </div>
</template>
