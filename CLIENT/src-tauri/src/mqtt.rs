
use rumqttc::{AsyncClient, Event, MqttOptions, Packet, QoS};
use serde::{Deserialize, Serialize};
use std::{
    sync::Mutex,
    time::Duration,
};
use tauri::{AppHandle, Emitter, State};
use tokio::sync::oneshot;

const MESSAGE_EVENT: &str = "mqtt://message";
const STATUS_EVENT: &str = "mqtt://status";

#[derive(Debug, Deserialize)]
#[serde(rename_all = "camelCase")]
pub struct MqttConnectConfig {
    pub host: String,
    pub port: u16,
    pub client_id: String,
    pub username: Option<String>,
    pub password: Option<String>,
    pub keep_alive_secs: Option<u64>,
}

#[derive(Debug, Deserialize)]
#[serde(rename_all = "camelCase")]
pub struct MqttPublishConfig {
    pub topic: String,
    pub payload: String,
    pub qos: Option<u8>,
    pub retain: Option<bool>,
}

#[derive(Debug, Deserialize)]
#[serde(rename_all = "camelCase")]
pub struct MqttSubscribeConfig {
    pub topic: String,
    pub qos: Option<u8>,
}

#[derive(Debug, Serialize, Clone)]
#[serde(rename_all = "camelCase")]
pub struct MqttMessage {
    pub topic: String,
    pub payload: String,
    pub qos: u8,
    pub retain: bool,
}

#[derive(Debug, Serialize, Clone)]
#[serde(rename_all = "camelCase")]
pub struct MqttStatus {
    pub state: String,
    pub message: Option<String>,
}

struct ConnectionHandle {
    client: AsyncClient,
    shutdown: oneshot::Sender<()>,
}

#[derive(Default)]
pub struct MqttState {
    connection: Mutex<Option<ConnectionHandle>>,
}

fn emit_status(app: &AppHandle, state: &str, message: Option<String>) {
    let _ = app.emit(
        STATUS_EVENT,
        MqttStatus {
            state: state.to_string(),
            message,
        },
    );
}

fn qos_from_u8(value: Option<u8>) -> Result<QoS, String> {
    match value.unwrap_or(0) {
        0 => Ok(QoS::AtMostOnce),
        1 => Ok(QoS::AtLeastOnce),
        2 => Ok(QoS::ExactlyOnce),
        value => Err(format!("Invalid MQTT QoS: {value}. Expected 0, 1 or 2.")),
    }
}

#[tauri::command]
pub async fn mqtt_connect(
    app: AppHandle,
    state: State<'_, MqttState>,
    config: MqttConnectConfig,
) -> Result<(), String> {
    if config.host.trim().is_empty() {
        return Err("MQTT host cannot be empty".into());
    }

    if config.client_id.trim().is_empty() {
        return Err("MQTT client ID cannot be empty".into());
    }

    // Replace any existing connection.
    let previous = {
        let mut guard = state
            .connection
            .lock()
            .map_err(|e| e.to_string())?;

        guard.take()
    };

    if let Some(previous) = previous {
        let _ = previous.shutdown.send(());
    }

    let mut options = MqttOptions::new(
        config.client_id,
        config.host,
        config.port,
    );

    options.set_keep_alive(Duration::from_secs(
        config.keep_alive_secs.unwrap_or(30),
    ));

    options.set_clean_session(true);

    if let (Some(username), Some(password)) =
        (config.username, config.password)
    {
        options.set_credentials(username, password);
    }

    let (client, mut eventloop) = AsyncClient::new(options, 100);
    emit_status(&app, "connecting", None);

    // The first poll completes the MQTT handshake and rejects refused logins.
    if let Err(error) = eventloop.poll().await {
        let message = error.to_string();
        emit_status(&app, "disconnected", Some(message.clone()));
        return Err(message);
    }

    let (shutdown_tx, mut shutdown_rx) = oneshot::channel::<()>();

    {
        let mut guard = state
            .connection
            .lock()
            .map_err(|e| e.to_string())?;

        *guard = Some(ConnectionHandle {
            client,
            shutdown: shutdown_tx,
        });
    }

    emit_status(&app, "connected", None);

    // The event loop must remain alive to drive MQTT traffic.
    tauri::async_runtime::spawn(async move {
        loop {
            tokio::select! {
                _ = &mut shutdown_rx => {
                    break;
                }

                result = eventloop.poll() => {
                    match result {
                        Ok(Event::Incoming(Packet::ConnAck(_))) => {
                            emit_status(&app, "connected", None);
                        }

                        Ok(Event::Incoming(Packet::Publish(packet))) => {
                            let message = MqttMessage {
                                topic: packet.topic,
                                payload: String::from_utf8_lossy(
                                    &packet.payload
                                ).into_owned(),
                                qos: match packet.qos {
                                    QoS::AtMostOnce => 0,
                                    QoS::AtLeastOnce => 1,
                                    QoS::ExactlyOnce => 2,
                                },
                                retain: packet.retain,
                            };

                            let _ = app.emit(MESSAGE_EVENT, message);
                        }

                        Ok(_) => {}

                        Err(error) => {
                            emit_status(
                                &app,
                                "reconnecting",
                                Some(error.to_string()),
                            );

                            // Avoid spinning during repeated failures.
                            tokio::select! {
                                _ = &mut shutdown_rx => break,
                                _ = tokio::time::sleep(
                                    Duration::from_secs(1)
                                ) => {}
                            }
                        }
                    }
                }
            }
        }

        emit_status(&app, "disconnected", None);
    });

    Ok(())
}

#[tauri::command]
pub async fn mqtt_publish(
    state: State<'_, MqttState>,
    config: MqttPublishConfig,
) -> Result<(), String> {
    let qos = qos_from_u8(config.qos)?;

    let client = {
        let guard = state
            .connection
            .lock()
            .map_err(|e| e.to_string())?;

        guard
            .as_ref()
            .map(|connection| connection.client.clone())
            .ok_or_else(|| "MQTT is not connected".to_string())?
    };

    client
        .publish(
            config.topic,
            qos,
            config.retain.unwrap_or(false),
            config.payload.into_bytes(),
        )
        .await
        .map_err(|e| e.to_string())
}

#[tauri::command]
pub async fn mqtt_subscribe(
    state: State<'_, MqttState>,
    config: MqttSubscribeConfig,
) -> Result<(), String> {
    let qos = qos_from_u8(config.qos)?;

    let client = {
        let guard = state
            .connection
            .lock()
            .map_err(|e| e.to_string())?;

        guard
            .as_ref()
            .map(|connection| connection.client.clone())
            .ok_or_else(|| "MQTT is not connected".to_string())?
    };

    client
        .subscribe(config.topic, qos)
        .await
        .map_err(|e| e.to_string())
}

#[tauri::command]
pub async fn mqtt_disconnect(
    state: State<'_, MqttState>,
) -> Result<(), String> {
    let connection = {
        let mut guard = state
            .connection
            .lock()
            .map_err(|e| e.to_string())?;

        guard.take()
    };

    if let Some(connection) = connection {
        // Queue a graceful MQTT DISCONNECT before stopping the loop.
        let _ = connection.client.disconnect().await;
        let _ = connection.shutdown.send(());
    }

    Ok(())
}
