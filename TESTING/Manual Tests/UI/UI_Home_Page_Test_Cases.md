# UI Home Page Test Cases

## Test Name: The "Today's Expenditure" component displays the most recently collected value for usage 

Test Steps: 

1. The user logs into their account 

2. The user opens the home menu 

3. The user clicks on the "Today's Expenditure" dropdown 

Prerequisites: 

- The user is logged in as an authenticated user 

Test Data: 

- Test data has been input for a day 

Expected Results: 

- The "Today's Expenditure" number shows the current total expenditure from the entire day of readings. 

 

------------------------------------------------------------ 

## Test Name: The "Current Consumption" component displays the most recently collected value for usage. 

Test Steps: 

1. The user logs into their account 

2. The user opens the home menu 

3. The user clicks on the "Current Consumption" dropdown 

Prerequisites: 

- The user must be logged in as an authenticated user 

Test Data: 

- Input a set of data for the current day 

Expected Results: 

- The figure displayed must show the most recent data point collected for kWh. 

 

--------------------------------------------------------------------------- 

## Test Name: The dropdown panel hides/shows the "Today's Expenditure" panel 

Test Steps: 

1. The user logs into their account 

2. The user clicks on the home page 

3. The user clicks on the "Today's Expenditure" dropdown 

Prerequisites: 

- The user is authenticated 

Test Data: 

- The user clicks on the "Today's Expenditure" dropdown 

Expected Results: 

- The "Today's Expenditure" panel drops down, and displays the information showing the current day's total expenditure 

-------------------------------------------------------------------------------- 

## Test Name: The dropdown panel hides/shows the "Current Consumption" panel 

Test Steps: 

1. The user logs into their account 

2. The user clicks on the home page 

3. The user clicks on the "Current Consumption" dropdown 

Prerequisites: 

- The user is authenticated 

Test Data: 

- The user clicks on the "Current Consumption" dropdown 

Expected Results: 

- The "Current Consumption" panel drops down, and displays the information showing the latest consumption point 

------------------------------------------------------------------------------ 

## Test Name: The dropdown panel hides/shows the "Today's Usage" panel 

Test Steps: 

1. The user logs into their account 

2. The user clicks on the home page 

3. The user clicks on the "Today's Usage" dropdown 

Prerequisites: 

- The user is authenticated 

Test Data: 

- The user clicks on the "Today's Usage" dropdown 

Expected Results: 

- The "Today's Usage" panel drops down, and displays the information graph showing the key points. 

---------------------------------------------------------------------------------------- 

## Test Name: The mouse point highlights more in depth information about specific points in time 

Test Steps: 

1. Open the home page 

2. Open the today's usage panel 

3. Hover over one of the data points 

Prerequisites: 

- Logged in as an authenticated user 

Test Data: 

- Send in a test reading from the current day 

Expected Results: 

- A small window will pop up over the point, displaying the exact date and time of the reading, along with the kWh reading. 

---------------------------------------------------------------------- 

## Test Name: The "Today's Usage" chart shows all readings for the current day, up to the current time 

Test Steps: 

1. Click on the home screen 

2. Open the "Today's Usage" Tab 

Prerequisites: 

- User is logged in with authenticated account 

Test Data: 

- Readings from the last two days is input into the system 

Expected Results: 

- The graph shows all of the current readings, up until the current time, with no more time shown than required. 

- The graph only shows inputs from the current day, and not past days. 

------------------------------------------------------------------------- 

## Test Name: To authenticate the home button functions as intended 

Test Steps: 

1. Authenticated User clicks the home button 

Prerequisites: 

- The user has logged into the software with a valid username and password. 

Test Data: 

- Authenticated User clicks button 

Expected Results: 

- The Home Page successfully launches after the user clicks on the Home Button. 
 

- The home page displays all of the tabs:

        1. Today's Usage 

        2. Current Consumption 

        3. Today's Expenditure 

--------------------------------------------------------------------- 