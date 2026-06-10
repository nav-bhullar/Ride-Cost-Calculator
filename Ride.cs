using System;

namespace RideCostCalculator
{
    /*
        Ride Class

        This class contains the business logic
        for calculating ride fares.

        Demonstrates OOP principles by keeping
        calculation logic separate from the UI.
    */

    public class Ride
    {
        // Properties
        public double Distance { get; set; }

        public string RideType { get; set; }

        /*
            Method to calculate fare
            based on ride type, taxes,
            and service fee.
        */

        public double CalculateFare()
        {
            double baseRate;

            // Different rate based on ride type

            if (RideType == "Direct")
            {
                baseRate = 2.00;
            }
            else
            {
                baseRate = 1.25;
            }

            // Base ride cost
            double fare = Distance * baseRate;

            // Service fee
            double serviceFee = 3.00;

            // Tax rate (13%)
            double tax = (fare + serviceFee) * 0.13;

            // Final fare
            double totalFare =
                fare + serviceFee + tax;

            return totalFare;
        }
    }
}