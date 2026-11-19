# Bill Service Test Cases

## Test Name: Same Reading cannot be processed twice

### Class Name: Bill Service

### Test Description:

When a new reading comes in, if that reading has already been accounted for, then it should be ignored (incase the same reading is sent twice by mistake).

### Prerequisites: 

- Client Store (Type: Concurrent Dictionary)
- Reading Repository
- Billing Settings

### Test Data: 

- Enter same MeterReading twice (with the same GUID)

### Expected Results: 

- The class returns null.

 

------------------------------------------------------------

## Test Name: Duplicate Readings are not added to the meter's reading history

### Class Name: Bill Service

### Test Description:

If a duplicate reading is recieved (two records with the same GUID), both readings should not be added to the meter's reading history.

### Prerequisites: 

- Client Store (Type: Concurrent Dictionary)
- Reading Repository
- Billing Settings

### Test Data: 

- Enter same MeterReading twice (with the same GUID)

### Expected Results: 

- The class returns null, AND there is not a matching record GUID in the meter's reading history.

 

------------------------------------------------------------

## Test Name: Reading's with timestamps older than the latest readings are not processed.

### Method Name: outOfOrder

### Test Description:

If a reading is recieved that is older than the most recent timestamp, then it should not be processed.

### Prerequisites: 

- Client Store (Type: Concurrent Dictionary)
- Reading Repository
- Billing Settings

### Test Data: 

- Enter a reading with an earlier date than the one that is previously stored.

### Expected Results: 

- The class returns null, AND the console message is output "Received out of order timestamp for {meterReading.MeterId}. Ignoring reading."

 

------------------------------------------------------------

## Test Name: Reading's with a lower kWH value to the last reading should not be processed.

### Class Name: HandleReading

### Test Description: 

If a reading is recieved that has a smaller kWH reading than the last reading, then it should be ignored and not processed, since kWH always goes up and cannot go down. 

### Prerequisites: 

- Client Store (Type: Concurrent Dictionary)
- Reading Repository
- Billing Settings

### Test Data: 

- Enter a reading with a smaller kWH value than the one that is previously stored.

### Expected Results: 

- The class returns null, AND the console message is output "Received reading that is lower than previous. Ignoring reading."

 

------------------------------------------------------------

## Test Name: For valid readings, the most recent record in Client Store should be the most recent reading.

### Method Name: outOfOrder

### Test Description: 

When a reading is recieved and accepted as valid, it should be added to the Client Store as a new reading, and should then be the last reading in the list.

### Prerequisites: 

- Client Store (Type: Concurrent Dictionary)
- Reading Repository
- Billing Settings
- Valid Reading submitted

### Test Data: 

- Enter a valid reading:

    - Non-Duplicate
    - kWH is bigger than previous reading
    - Timestamp is the newest timestamp

### Expected Results: 

- The client store's latest record is the newly entered reading.

 

------------------------------------------------------------

## Test Name: For valid readings, the bill message is succesfully returned.

### Class Name: HandingReading

### Test Description: 

When a valid reading is taken, a bill message is returned, with information about the reading/billing amount.

### Prerequisites: 

- Client Store (Type: Concurrent Dictionary)
- Reading Repository
- Billing Settings
- Valid Reading submitted

### Test Data: 

- Enter a valid reading:

    - Non-Duplicate
    - kWH is bigger than previous reading
    - Timestamp is the newest timestamp

### Expected Results: 

- An accurate bill message is returned. 

 

------------------------------------------------------------

## Test Name: For valid readings, the bill should be calculated. 

### Class Name: Bill Service
### Method Name: CalculateBill

### Test Description: 

When a valid reading is taken, a bill is generated. This must be generated in the correct way to output the correct price.

### Prerequisites: 

- Client Store (Type: Concurrent Dictionary)
- Reading Repository
- Billing Settings
- Valid Reading submitted

### Test Data: 

- Enter a valid reading:

    - Non-Duplicate
    - kWH is bigger than previous reading
    - Timestamp is the newest timestamp

### Expected Results: 

- An accurate bill amount is calculated and stored in bill variable. 

 

------------------------------------------------------------