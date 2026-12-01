import { defineStore } from "pinia"
import { ref, watch } from "vue";
import { useMqtt } from "../composables/useMqtt";

type MeterBill = {
    billId: string;
    meterId: string;
    timestamp: string;
    priceToPay: number;
};

type MeterReading = {
    timestamp: number;
    kwh: number;
};

export const useMqttStore = defineStore("mqtt", () => {

    const mqtt = useMqtt();
    const clientId = ref<string>("");
    const debugMode = ref<boolean>(false);
    const readingInterval = ref<number>(30);
    const lastReading = ref<number>(0);
    const readingHistory = ref<MeterReading[]>([]);
    const latestBill = ref<MeterBill | null>(null);
    const latestAlert = ref<{ content: string } | null>(null);
    const maxReadingInterval = Math.floor(2_147_483_647 / 1000);
    const lastReadingTime = ref<string>(new Date().toLocaleString())
    let submittingScheduledReading = false;

    watch([debugMode, readingInterval, clientId, () => mqtt.status.value.state],
        ([enabled, seconds, id, state], _, onCleanup) => {
            if (!enabled || !id || state !== "connected"
                || !Number.isInteger(seconds) || seconds < 1 || seconds > maxReadingInterval) return;

            const timer = setInterval(async () => {
                if (submittingScheduledReading) return;

                submittingScheduledReading = true;
                try {
                    await submitReading();
                } catch (error) {
                    console.warn("Could not submit scheduled meter reading", error);
                } finally {
                    submittingScheduledReading = false;
                }
            }, seconds * 1000);
            onCleanup(() => clearInterval(timer));
        });

    watch(() => mqtt.messages.value.at(-1), (message) => {
        if (!clientId.value || message?.topic !== `meters/${clientId.value}/history`) return;

        try {
            const payload: { history?: ({ timestamp?: unknown; kwh?: unknown } | null)[] } | null =
                JSON.parse(message.payload);
            if (!Array.isArray(payload?.history)) return;

            const kwh = payload.history.at(-1)?.kwh;
            if (typeof kwh === "number" && Number.isFinite(kwh)) {
                lastReading.value = kwh;
            }

            const readings: MeterReading[] = [];
            for (const reading of payload.history) {
                if (typeof reading?.timestamp !== "string" || typeof reading.kwh !== "number") continue;

                const timestamp = Date.parse(reading.timestamp);
                if (Number.isFinite(timestamp) && Number.isFinite(reading.kwh) && reading.kwh >= 0) {
                    readings.push({ timestamp, kwh: reading.kwh });
                }
            }
            readingHistory.value = readings.sort((a, b) => a.timestamp - b.timestamp);
        } catch (error) {
            console.warn("Could not parse MQTT meter history", error);
        }
    }, { flush: "sync" });

    watch(() => mqtt.messages.value.at(-1), (message) => {
        if (!clientId.value || message?.topic !== `meters/${clientId.value}/bill`) return;

        try {
            const bill: Partial<MeterBill> | null = JSON.parse(message.payload);
            if (bill?.meterId === clientId.value
                && typeof bill.billId === "string"
                && typeof bill.timestamp === "string" && Number.isFinite(Date.parse(bill.timestamp))
                && typeof bill.priceToPay === "number" && Number.isFinite(bill.priceToPay)) {
                latestBill.value = {
                    billId: bill.billId,
                    meterId: bill.meterId,
                    timestamp: bill.timestamp,
                    priceToPay: bill.priceToPay,
                };
            }
        } catch (error) {
            console.warn("Could not parse MQTT bill", error);
        }
    }, { flush: "sync" });

    watch(() => mqtt.messages.value.at(-1), (message) => {
        if (!clientId.value || message?.topic !== `meters/${clientId.value}/alerts`) return;

        try {
            const alert: { alertContent?: unknown } | null = JSON.parse(message.payload);
            if (typeof alert?.alertContent === "string" && alert.alertContent.trim()) {
                latestAlert.value = { content: alert.alertContent.trim() };
            }
        } catch (error) {
            console.warn("Could not parse MQTT alert", error);
        }
    }, { flush: "sync" });

    async function connect(id: string, password: string) {
        if (mqtt.status.value.state === "connected" && clientId.value === id) {
            console.log("Client is already connected to the broker - skipping reconnection.");
            return;
        }

        await mqtt.connect({
            clientId: id,
            host: "localhost",
            port: 1883,
            username: id,
            password: password,
        });

        if (clientId.value !== id) {
            latestBill.value = null;
            latestAlert.value = null;
            readingHistory.value = [];
            lastReading.value = 0;
        }
        clientId.value = id;
        console.log("Connected to MQTT broker");
    }

    async function subscribeToTopics() {
        await mqtt.subscribe(`meters/${clientId.value}/history`);
        await mqtt.subscribe(`meters/${clientId.value}/bill`, 1);
        await mqtt.subscribe(`meters/${clientId.value}/register`);
        await mqtt.subscribe(`meters/${clientId.value}/alerts`);
    }

    async function register() {
        const registerPayload = JSON.stringify({
            MeterId: clientId.value,
            Timestamp: new Date().toISOString(),
        });
        await mqtt.publish(`meters/${clientId.value}/register`, registerPayload, 0);
    }

    function generateKWh(min = 0.2, max = 3.5): number {
        const consumption = Math.random() * (max - min) + min;

        lastReading.value = Number((lastReading.value + consumption).toFixed(1));

        return lastReading.value;
    }

    async function submitReading() {
        const reading = {
            ReadingId: crypto.randomUUID(),
            MeterId: clientId.value,
            Timestamp: new Date().toISOString(),
            Kwh: generateKWh()
        }

        await mqtt.publish(`meters/${clientId.value}/readings`, JSON.stringify(reading), 0);
        if (clientId.value === reading.MeterId) {
            readingHistory.value.push({ timestamp: Date.parse(reading.Timestamp), kwh: reading.Kwh });
            readingHistory.value.sort((a, b) => a.timestamp - b.timestamp);
        }

        lastReadingTime.value = new Date().toLocaleString();
    }

    return {
        client: mqtt,
        clientId,
        connect,
        subscribeToTopics,
        register,
        debugMode,
        readingInterval,
        maxReadingInterval,
        submitReading,
        lastReading,
        readingHistory,
        latestBill,
        latestAlert,
        lastReadingTime
    }
});
