# Windows Ride Cost Calculator

A Windows desktop application developed using C# and .NET in Visual Studio. The application calculates ride fares based on travel distance, ride type, taxes, and service fees.

## Features

- Calculate ride fare based on distance
- Support for Direct and Pool ride types
- Automatic tax and service fee calculation
- User input validation
- Dynamic fare calculation
- Object-oriented design using separate business logic classes
- Simple Windows Forms user interface

## Technologies Used

- C#
- .NET Framework
- Windows Forms
- Visual Studio
- Object-Oriented Programming (OOP)


## Fare Calculation Logic

### Direct Ride

```text
Rate = $2.00 per km
```

### Pool Ride

```text
Rate = $1.25 per km
```

### Additional Charges

```text
Service Fee = $3.00
Tax = 13%
```

## Example

```text
Distance: 10 km
Ride Type: Direct

Base Fare = $20.00
Service Fee = $3.00
Tax = $2.99

Total Fare = $25.99
```

## Future Enhancements

- Ride history tracking
- Multiple vehicle categories
- Discount coupons
- Database integration
- Fare receipt generation
- Monthly ride reports