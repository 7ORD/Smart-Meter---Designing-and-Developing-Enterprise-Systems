import { defineStore } from "pinia"
import { ref } from "vue";
import { useMqtt } from "../composables/useMqtt";

export const useMqttStore = defineStore("mqtt", () => {

    const mqtt = useMqtt();
    const clientId = ref<string>("");

    async function connect() {
        if (mqtt.status.value.state === "connected") {
            console.log("Client is already connected to the broker - skipping reconnection.");
            return;
        }

        await mqtt.connect({
            clientId: clientId.value,
            host: "localhost",
            port: 1883
        }).catch((err) => {
            console.error(`Error connecting to MQTT broker - ${err}`)
        });

        console.log("Connected to MQTT broker");
    }

    async function subscribeToTopics() {
        await mqtt.subscribe(`${clientId.value}/register`);
        await mqtt.subscribe(`${clientId}/alerts`);
    }

    async function register() {
        const registerPayload = JSON.stringify({
            clientId: clientId,
            timestamp: new Date().toString(),
        });
        await mqtt.publish(`${clientId.value}/register`, registerPayload, 0);
    }


    return {
        client: mqtt,
        clientId,
        connect,
        subscribeToTopics,
        register
    }
});
