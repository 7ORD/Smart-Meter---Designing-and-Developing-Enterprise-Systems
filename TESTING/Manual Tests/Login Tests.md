# Login Tests

## Test Name: The user can login with a valid Meter ID and pin

Test Steps: 

1. User enters a valid Meter ID

2. User enters a valid pin

Prerequisites: 

- User has valid login credentials

Test Data: 

- Valid Login used

Expected Results: 

- After the user enters the valid login (meter ID and pin), and clicks submit, the application opens on the home page


Results:

✅ **PASSED**

**Valid Meter ID and Password combination are entered, granting access to the home screen**

![Valid Credentials](<UI/Testing Screenshots/Valid_Credentials.png>)


--------------------------------------------------------------------- 

## Test Name: The user cannot login with an invalid meter ID

Test Steps: 

1. User enters an invalid meter ID

Prerequisites: 

- None

Test Data: 

- Invalid meter ID used

Expected Results: 

- After the user enters the invalid meter ID and clicks submit, an error message appears, and does not allow the user entry.


Results:

✅ **PASSED**

**Invalid Meter ID is entered**

![Invalid MeterID](<UI/Testing Screenshots/Invalid_MeterID.png>)

--------------------------------------------------------------------- 

## Test Name: The user cannot login with an invalid pin

Test Steps: 

1. User enters a valid meter ID

2. User enters an invalid pin

Prerequisites: 

- User has a valid meter ID

Test Data: 

- A valid meter ID is entered followed by an invalid pin.

Expected Results: 

- After the user enters the valid meter ID but invalid pin and clicks submit, an error message appears, and does not allow the user entry.


Results:

✅ **PASSED**

**Valid Meter ID is entered, followed by an invalid pin**

![Invalid Pin](<UI/Testing Screenshots/Invalid_Pin.png>)

--------------------------------------------------------------------- 