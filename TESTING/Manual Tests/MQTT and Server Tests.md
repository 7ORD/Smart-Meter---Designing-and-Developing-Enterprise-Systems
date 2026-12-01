# MQTT and Server Tests

## Test Name: When a new meter is connected, the system acknowledges the connection.

Test Steps: 

1. Log in as a new meter

2. View the backend server response

Prerequisites: 

- A brand new meter account

Test Data: 

- A brand new meter account with no previous connections

Expected Results: 

- "New Meter Recorded" - displayed in the docker terminal


Results:

✅ **PASSED**

![New Meter Recorded Displayed](<UI/Testing Screenshots/New_Meter_Recorded_Displayed.png>)

--------------------------------------------------------------------- 

## Test Name: If the server and MQTT broker are not online, the meter information cannot be viewed

Test Steps: 

1. Turn off MQTT Broker and Server Connections

2. Try to login with valid meter ID and pin

Prerequisites: 

- A valid meter ID and pin 

Expected Results: 

- An error message is displayed and the user is unable to log into the account.


Results:

✅ **PASSED**

**The Docker Container has been disconnected (disconnecting the Server and MQTT Broker)**

![Docker Container Disconnected](<UI/Testing Screenshots/Docker_Container_Disconnected.png>)

**The user is unable to log in even with a valid meter ID and pin**

![MQTT Sign In Failed](<UI/Testing Screenshots/MQTT_Sign_In_Failed.png>)

--------------------------------------------------------------------- 

## Test Name: The MQTT Broker receives the meter readings, which are communicated to the server

Test Steps: 

1. The user logs into their account 

2. A few meter readings are generated/sent.


Prerequisites: 

- The user is logged in as an authenticated user
- At least 2 meter readings have been generated/sent


Test Data: 

- At least 2 randomly generated meter readings have been sent

Expected Results: 

- The randomly generated meter readings appear in the MQTT Broker backend, where these messages are then communicated with both the server and client.


Results:

✅ **PASSED**

**Meter readings are sent through the MQTT broker**

![Meter Readings MQTT](<UI/Testing Screenshots/Meter_Readings_MQTT.png>)

---------------------------------------------------------------------

## Test Name: The MQTT Broker receives the bill calculations, which are communicated to the client

Test Steps: 

1. The user logs into their account 

2. A few meter readings are generated/sent.


Prerequisites: 

- The user is logged in as an authenticated user
- At least 2 meter readings have been generated/sent


Test Data: 

- At least 2 randomly generated meter readings have been sent

Expected Results: 

- The results of the billing calculations from the server side are shown in the MQTT Broker backend, where these messages are then communicated with both the server and client.


Results:

✅ **PASSED**

**Billing calculations are sent through the MQTT broker**

![Bill Calculations MQTT](<UI/Testing Screenshots/Bill_Calculations_MQTT.png>)

--------------------------------------------------------------------- 

## Test Name: The server should not run without the MQTT broker running beforehand

Test Steps: 

1. Start the server image in docker without starting the MQTT Mosquitto image.


Prerequisites: 

- None


Expected Results: 

- The server should not run without the MQTT broker running, and should attempt to reconnect, checking that connection.


Results:

✅ **PASSED**

**Server doesn't connect, and retries to see if the MQTT broker is connected**

![Server Doesn't Run Without MQTT Broker](<UI/Testing Screenshots/Server_Doesn't_Run_Without_MQTT_Broker.png>)

--------------------------------------------------------------------- 

# Meters Connected Concurrently Tests

## Test Name: 12 Meters can run concurrently on the server

Test Steps: 

1. Logged into 12 meters, all of which are sending readings to the server.

Prerequisites: 

- 12 meters are logged in at once


Test Data: 

- 12 meters are sending readings into the Server concurrently

Expected Results: 

- All of the meters are connected to the server and MQTT broker, and the individual readings are being processed.


Results:

✅ **PASSED**

**Docker shows that all 12 meters have been recorded successfully as connected**

![Docker 12 Meters Connected Concurrently](<UI/Testing Screenshots/Docker_12_Meters_Connected_Concurrently.png>)

**MQTT Broker shows the connections have been made, and the readings are being processed**

![12 Meters Connected Concurrently](<UI/Testing Screenshots/12_Meters_Connected_Concurrently.png>)

--------------------------------------------------------------------- 