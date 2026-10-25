# Useful test commands
This command can be used to send a test message through to the broker that the server should be able to receive:
```
docker exec mosquitto mosquitto_pub -t 'meters/1/readings' -m '{\"ReadingId\":\"00000000-0000-0000-0000-000000000026\",\"MeterId\":\"1\" , \"Kwh\":\"10\", \"Timestamp\": \"2026-10-23T14:30:00+00:00\"}'
```
Requires the mosquitto docker container to be running (can be found in the DOCKER directory of the repository)