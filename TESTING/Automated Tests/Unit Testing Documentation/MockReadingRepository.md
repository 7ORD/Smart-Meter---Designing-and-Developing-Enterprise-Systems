# Mock Reading Repository Test Cases

## Test Name: TESTMRea0001_20_Mock_Readings_Are_Returned

### Class Name: Mock Reading Repository - GetAll()

### Test Description:

When the GetAll method is called, it should create 20 randomly generated mock readings that are populated into a list.

### Prerequisites: 

- None

### Test Data: 

- Call the GetAll() method from the MockReadingRepository Class.

### Expected Results: 

- A list with length 20 is returned.

 

------------------------------------------------------------

## Test Name: TESTMRea0002_20_Mock_Readings_Related_To_A_Specific_Meter_Are_Returned

### Class Name: Mock Reading Repository - GetAllById()

### Test Description:

When the GetAllById method is called, it should create 20 randomly generated mock readings that are populated into a list, all related to the entered meter id.

### Prerequisites: 

- None

### Test Data: 

- Call the GetAllById() method from the MockReadingRepository Class, referencing a specific meter as an input. 

### Expected Results: 

- A list with length 20 is returned, with each record relating to the specified meter.

 

------------------------------------------------------------