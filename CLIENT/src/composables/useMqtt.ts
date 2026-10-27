import { onMounted, onUnmounted, ref } from "vue";
import { mqtt, type MqttConnectConfig, type MqttMessage, type MqttQos, type MqttStatus } from "../lib/mqtt";


export function useMqtt() {
    const status = ref<MqttStatus>(mqtt.status);
    const messages = ref<MqttMessage[]>([]);
    const error = ref<string | null>(null);

    let removeMessageListener: (() => void) | undefined;
    let removeStatusListener: (() => void) | undefined;
    let mounted = false;

    onMounted(async () => {
        mounted = true;

        try {
            await mqtt.initAsync();

            if (!mounted) return;

            removeMessageListener = mqtt.onMessage((message) => {
                messages.value.push(message);

                if (messages.value.length > 500) {
                    messages.value.shift();
                }
            })

            removeStatusListener = mqtt.onStatus((nextStatus) => {
                status.value = nextStatus;
                error.value = nextStatus.message ?? null;
            })
            status.value = mqtt.status;

        } catch (cause) {
            error.value = cause instanceof Error ? cause.message : String(cause);
        }
    })

    onUnmounted(() => {
        mounted = false;
        removeMessageListener?.();
        removeStatusListener?.();
    });

    async function connect(config: MqttConnectConfig) {
        error.value = null
        try {
            await mqtt.connect(config);
        } catch (cause) {
            error.value = cause instanceof Error ? cause.message : String(cause);
            throw cause;
        }
    }

    async function publish(topic: string, payload: string, qos: MqttQos, retain = false) {
        await mqtt.publish({ topic, payload, qos, retain });
    }

    async function subscribe(topic: string, qos: MqttQos = 0) {
        await mqtt.subscribe({ topic, qos });
    }

    async function disconnect() {
        await mqtt.disconnect();
    }

    return {
        status, messages, error, connect, publish, subscribe, disconnect
    }
}