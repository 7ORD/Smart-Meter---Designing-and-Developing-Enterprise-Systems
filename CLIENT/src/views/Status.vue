<script setup lang="ts">
import { ref } from 'vue';
import { useMqtt } from '../composables/useMqtt';
import Card from '../components/Card.vue';
import type { MqttConnectionStatus } from '../lib/mqtt';
import IconRefresh from '../assets/IconRefresh.vue';

const { status, messages, error, connect, publish, subscribe, disconnect } = useMqtt();

const host = ref('localhost');
const port = ref(1883);
const topic = ref('test/test-topic');
const payload = ('22.5');

const message = ref<string>('');

async function tryConnect() {
    try {
        await connect({
            host: host.value,
            port: port.value,
            clientId: `client-${crypto.randomUUID()}`
        })
    } catch (error) {
        console.error('MQTT Setup failed: ', error);
    }
}

async function sendTestMessage() {
    await publish(topic.value, message.value, 0)
}

function calculateConnectonColour(status: MqttConnectionStatus) {
    switch (status) {
        case 'disconnected':
            return 'bg-red-500';
        case 'connecting':
            return 'bg-amber-500';
        case 'connected':
            return 'bg-green-500';
        case 'reconnecting':
            return 'bg-amber-500';
    }
}
</script>

<template>
    <div class="p-8 flex flex-col gap-3">
        <Card title="Server Communication">
            <div class="flex flex-row gap-3">
                <span class="size-5 rounded-full my-auto" :class="calculateConnectonColour(status.state)" />
                <span class="my-auto capitalize">Status: {{ status.state }}</span>
                <button
                    class="ml-auto flex flex-row gap-3 cursor-pointer text-white bg-green-500 disabled:bg-green-500/40 rounded-lg p-3"
                    @click="tryConnect()" :disabled="status.state !== 'disconnected'">
                    <IconRefresh class="my-auto text-2xl" />
                    <span class="my-auto">{{ status.state === 'disconnected' ? 'Connect' : 'Connected' }}</span>
                </button>
            </div>
        </Card>

        <Card title="Test Comms">
            <div class="flex flex-row gap-3">
                <input type="text" v-model="message" class="w-100 border rounded-lg px-3" />
                <button
                    class="ml-auto flex flex-row gap-3 cursor-pointer text-white bg-green-500 disabled:bg-green-500/40 rounded-lg p-3"
                    @click="sendTestMessage()">
                    <span class="my-auto">Send Test Message</span>
                </button>
            </div>
        </Card>
    </div>
</template>