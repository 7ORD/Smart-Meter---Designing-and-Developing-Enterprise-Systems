# UI Component Tests

# Home Bar Button Tests

## Test Name: To authenticate the home button functions as intended, and shows the relevant content

Test Steps: 

1. Authenticated User clicks the home button 

Prerequisites: 

- User is logged in with authenticated account 

Test Data: 

- Authenticated User clicks Home button 

Expected Results: 

- The Home Page successfully opens after the user clicks on the Home Button. 
 

- The home page displays all of the components:

        1. Monthly Usage 

        2. Current Consumption 

        3. Latest Bill

        4. Last Reading

Results:

✅ **PASSED**

**Home Page is displayed after Home Button is clicked**

![Home Page](<UI/Testing Screenshots/Home_Page.png>)

--------------------------------------------------------------------- 

## Test Name: To authenticate the usage button functions as intended, and shows the relevant content

Test Steps: 

1. Authenticated User clicks the usage button 

Prerequisites: 

- User is logged in with authenticated account 

Test Data: 

- Authenticated User clicks Usage button 

Expected Results: 

- The Usage Page successfully opens after the user clicks on the Usage Button. 
 

- The usage page displays all of the components:

        1. Monthly Usage

        2. Current Consumption 


Results:

✅ **PASSED**

**Usage Page is displayed after Usage Button is clicked**

![Usage Page](<UI/Testing Screenshots/Usage_Page.png>)

--------------------------------------------------------------------- 

## Test Name: To authenticate the Bills button functions as intended, and shows the relevant content

Test Steps: 

1. Authenticated User clicks the Bills button 

Prerequisites: 

- User is logged in with authenticated account 

Test Data: 

- Authenticated User clicks Bills button 

Expected Results: 

- The Bills Page successfully opens after the user clicks on the Bills Button. 
 

- The Bills page displays all of the components:

        1. Latest Bill

        2. Monthly Usage History



Results:

✅ **PASSED**

**Bills Page is displayed after Bills Button is clicked**

![Bills Page](<UI/Testing Screenshots/Bills_Page.png>)

--------------------------------------------------------------------- 

## Test Name: To authenticate the Status button functions as intended, and shows the relevant content

Test Steps: 

1. Authenticated User clicks the Status button 

Prerequisites: 

- User is logged in with authenticated account 

Test Data: 

- Authenticated User clicks Status button 

Expected Results: 

- The Status Page successfully opens after the user clicks on the Status Button. 
 

- The Bills page displays all of the components:

        1. Server Connection Status

        2. Meter ID



Results:

✅ **PASSED**

**Status Page is displayed after Status Button is clicked**

![Status Page](<UI/Testing Screenshots/Status_Page.png>)

--------------------------------------------------------------------- 



# Home Page Component Tests

## Test Name: The mouse point highlights more in depth information about specific points in time in the monthly usage component

Test Steps: 

1. Open the Home page (or usage page)

2. Hover over one of the data points 

Prerequisites: 

- Logged in as an authenticated user 

Test Data: 

- Randomly generated historic data has been sent in from the meter.

Expected Results: 

- A small window will pop up over the point, displaying the exact date  of the reading, along with the kWh reading for that month. 

Results:

✅ **PASSED**

**Daily Consumption Value displayed on Pop up Window in Client when bar is hovered over**

![Monthly Usage Graph Pop Up Displayed](<UI/Testing Screenshots/Monthly_Usage_Graph_Pop_Up_Displayed.png>)

---------------------------------------------------------------------- 

## Test Name: The "Monthly Usage" graph shows all readings for all the previous recorded months

Test Steps: 

1. Click on the Home page

Prerequisites: 

- User is logged in with authenticated account 

Test Data: 

- Randomly generated historic data has been sent in from the meter.

Expected Results: 

- The graph shows all of the recorded readings, up until the current month.

Results:

✅ **PASSED**

**Historic Reading Values sent in through MQTT Broker - recieved from meter (randomly generated)**

**Matching Consumption Values displayed on the graph**

![Historic Readings Graph Display](<UI/Testing Screenshots/Historic_Readings_Graph_Display.png>)

------------------------------------------------------------------------- 

## Test Name: The last reading component displays the time and date of the most recent reading.

Test Steps: 

1. Open the Home page


Prerequisites: 

- Logged in as an authenticated user 

Test Data: 

- A reading has been sent in/generated from the meter

Expected Results: 

- The last reading date and time matches the date and time of the latest reading which has been sent in through the MQTT Broker.

Results:

✅ **PASSED**

**MQTT Broker showing the latest reading time and date**

![Last Reading Timestamp MQTT](<UI/Testing Screenshots/Last_Reading_Timestamp_MQTT.png>)

**Matching Time and Date displayed on the Home Page**

![Last Reading Display](<UI/Testing Screenshots/Last_Reading_Display.png>)

---------------------------------------------------------------------- 

# Bills Page Tests

## Test Name: The "Latest Bill" component displays the total bill value within the current billing period for that meter

Test Steps: 

1. The user logs into their account 

2. The user opens the bills menu 


Prerequisites: 

- The user is logged in as an authenticated user 

Test Data: 

- Randomly generated data has been sent in from the meter.

Expected Results: 

- The cost under the "Latest Bill" component shows the total bill value within the current billing period for that meter. This matches the value that has been generated and sent into the MQTT broker, through the server and back to the client. The date of the most recent reading is displayed as well. 

Results:

✅ **PASSED**


**Bill Cost Value sent in through MQTT Broker - received from meter (randomly generated)**

![Bill Cost Value MQTT](<UI/Testing Screenshots/Bill_Cost_Value_MQTT.png>)

**Matching Bill Value displayed on Client**

![Latest Bill Cost Value Displayed](<UI/Testing Screenshots/Latest_Bill_Cost_Value_Displayed.png>)

 

------------------------------------------------------------ 

## Test Name: The "Monthly Usage History" component displays the usage history for the previously collected months for that particular meter.

Test Steps: 

1. The user logs into their account 

2. The user opens the bills menu 


Prerequisites: 

- The user is logged in as an authenticated user 

Test Data: 

- Randomly generated historic data has been sent in from the meter.

Expected Results: 

- The "Monthly Usage History" component displays the usage history for the previously collected months for that particular meter.

Results:

✅ **PASSED**


**Previous Month's Usage is shown in Monthly Usage History Component**

![Monthly Usage History Table](<UI/Testing Screenshots/Monthly_Usage_History_Table.png>)
 

------------------------------------------------------------ 

# Usage Page Tests

## Test Name: The "Current Consumption" component displays the most up to date value for the month's consumption. 

Test Steps: 

1. The user logs into their account 

2. The user opens the Usage Tab.

Prerequisites: 

- The user must be logged in as an authenticated user
- There must be at least one reading sent in from the meter

Test Data: 

- Randomly generated data has been sent in from the meter.

Expected Results: 

- The figure displayed must show the total kWh reading for the month.

Results:

✅ **PASSED**

**Consumption Value displayed on Client**

![Current Consumption kWh Value Displayed](<UI/Testing Screenshots/Current_Consumption_kWh_Value_Displayed.png>)


---------------------------------------------------------------------------------------- 



# Status Page Tests

## Test Name: The "Server Connection" component displays the "Reconnecting" Message when connection is lost to the server.

Test Steps: 

1. The user logs into their account 

2. The user opens the Status Tab.

Prerequisites: 

- The server must be connected when logging in, and then disconnected after the user is logged in.


Expected Results: 

- The "Server Connection" component displays the "Reconnecting" Message when connection is lost to the server.

Results:

✅ **PASSED**


**Server status is reconnecting**

![Status Reconnecting](<UI/Testing Screenshots/Status_Reconnecting.png>)


---------------------------------------------------------------------------------------- 




