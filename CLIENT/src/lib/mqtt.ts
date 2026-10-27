import { invoke } from "@tauri-apps/api/core"
import { listen, type UnlistenFn } from "@tauri-apps/api/event"

export type MqttQos = 0 | 1 | 2;
export type MqttConnectionStatus = "disconnected" | "connecting" | "connected" | "reconnecting";
export interface MqttConnectConfig {
    host: string,
    port: number,
    clientId: string,
    username?: string,
    password?: string,
    keepAliveSecs?: number,
}
export interface MqttPublishConfig {
    topic: string,
    payload: string,
    qos?: MqttQos,
    retain?: boolean,
}
export interface MqttSubscribeConfig {
    topic: string,
    qos?: MqttQos,
}
export interface MqttMessage {
    topic: string,
    payload: string,
    qos: MqttQos,
    retain: boolean,
}
export interface MqttStatus {
    state: MqttConnectionStatus,
    message?: string | null
}

type MessageHandler = (message: MqttMessage) => void;
type StatusHandler = (status: MqttStatus) => void;

export class MqttClient {
    private messageHandlers = new Set<MessageHandler>();
    private statusHandlers = new Set<StatusHandler>();
    private unlistenMessage?: UnlistenFn;
    private unlistenStatus?: UnlistenFn;
    private setupPromise?: Promise<void>;

    private currentStatus: MqttStatus = {
        state: 'disconnected'
    }

    get status(): MqttStatus {
        return this.currentStatus
    }

    async initAsync(): Promise<void> {
        if (this.setupPromise) {
            return this.setupPromise
        }

        this.setupPromise = this.setupListeners().catch((error) => {
            this.setupPromise = undefined;
            throw error;
        });

        return this.setupPromise;
    }

    private async setupListeners(): Promise<void> {
        this.unlistenMessage = await listen<MqttMessage>(
            'mqtt://message',
            (event) => {
                for (const handler of this.messageHandlers) {
                    handler(event.payload)
                }
            },
        )

        try {
            this.unlistenStatus = await listen<MqttStatus>(
                'mqtt://status',
                (event) => {
                    this.currentStatus = event.payload

                    for (const handler of this.statusHandlers) {
                        handler(event.payload);
                    }
                }
            )
        } catch (error) {
            this.unlistenMessage()
            this.unlistenMessage = undefined
            throw error;
        }
    }

    async connect(config: MqttConnectConfig): Promise<void> {
        await this.initAsync()

        await invoke('mqtt_connect', { config })
    }

    async publish(config: MqttPublishConfig): Promise<void> {
        await invoke('mqtt_publish', { config });
    }

    async subscribe(config: MqttSubscribeConfig): Promise<void> {
        await invoke('mqtt_subscribe', { config });
    }

    async disconnect(): Promise<void> {
        await invoke('mqtt_disconnect');
    }

    onMessage(handler: MessageHandler): () => void {
        this.messageHandlers.add(handler);

        return () => {
            this.messageHandlers.delete(handler);
        }
    }

    onStatus(handler: StatusHandler): () => void {
        this.statusHandlers.add(handler)

        return () => {
            this.statusHandlers.delete(handler);
        }
    }

    async dispose(): Promise<void> {
        this.messageHandlers.clear()
        this.statusHandlers.clear()

        this.unlistenMessage?.();
        this.unlistenStatus?.();

        this.unlistenMessage = undefined;
        this.unlistenStatus = undefined;
        this.setupPromise = undefined;
    }
}

export const mqtt = new MqttClient();