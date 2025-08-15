using System;
using System.Collections.Generic;
using System.Linq;

public class FareRule
{
    public double BaseRate { get; set; }
    public double PeakMultiplier { get; set; }
    public double OffPeakMultiplier { get; set; }
    public double StudentDiscount { get; set; }
    public double SeniorDiscount { get; set; }

    public FareRule(double baseRate, double peakMultiplier, double offPeakMultiplier, double studentDiscount, double seniorDiscount)
    {
        BaseRate = baseRate;
        PeakMultiplier = peakMultiplier;
        OffPeakMultiplier = offPeakMultiplier;
        StudentDiscount = studentDiscount;
        SeniorDiscount = seniorDiscount;
    }
}

public class BusFareCalculator
{
    public static void Main(string[] args)
    {
        FareRule fareRule = new FareRule(
            baseRate: 1.00,         // $1.00 per km
            peakMultiplier: 1.50,     // 50% surcharge during peak
            offPeakMultiplier: 0.75,    // 25% discount during off-peak
            studentDiscount: 0.20,    // 20% discount for students
            seniorDiscount: 0.30      // 30% discount for seniors
        );

        double distanceKm;
        while (true)
        {
            Console.Write("Enter trip distance in km: ");
            if (double.TryParse(Console.ReadLine(), out distanceKm) && distanceKm > 0)
            {
                break;
            }
            Console.WriteLine("Invalid distance. Please enter a positive number.");
        }

        string timeSlot;
        while (true)
        {
            Console.Write("Enter time slot (peak/off-peak): ");
            timeSlot = Console.ReadLine().ToLower();
            if (timeSlot == "peak" || timeSlot == "off-peak")
            {
                break;
            }
            Console.WriteLine("Invalid time slot. Please enter 'peak' or 'off-peak'.");
        }

        string passengerType;
        while (true)
        {
            Console.Write("Enter passenger type (adult/student/senior): ");
            passengerType = Console.ReadLine().ToLower();
            if (passengerType == "adult" || passengerType == "student" || passengerType == "senior")
            {
                break;
            }
            Console.WriteLine("Invalid passenger type. Please enter 'adult', 'student', or 'senior'.");
        }

        Console.Write("Enter coupon codes (comma-separated, or leave blank): ");
        string couponCodesInput = Console.ReadLine();
        List<string> couponCodes = string.IsNullOrEmpty(couponCodesInput) ? new List<string>() : couponCodesInput.ToUpper().Split(',').Select(c => c.Trim()).ToList();

        // Calculate base fare
        double fare = distanceKm * fareRule.BaseRate;

        // Apply time-based multiplier
        if (timeSlot == "peak")
        {
            fare *= fareRule.PeakMultiplier;
        }
        else
        {
            fare *= fareRule.OffPeakMultiplier;
        }

        // Apply passenger-type discount
        switch (passengerType)
        {
            case "student":
                fare *= (1 - fareRule.StudentDiscount);
                break;
            case "senior":
                fare *= (1 - fareRule.SeniorDiscount);
                break;
            case "adult":
                // No discount for adults
                break;
            default:
                Console.WriteLine("Unknown passenger category. No discount applied."); // Should not happen due to validation
                break;
        }

        // Apply coupon discount
        double bestDiscount = GetBestCouponDiscount(couponCodes, fare);
        fare -= bestDiscount;

        // Ensure fare is not negative
        fare = Math.Max(0, fare);

        Console.WriteLine($"\nCalculated Fare: ${fare:F2}");
    }

    static double GetBestCouponDiscount(List<string> couponCodes, double fare)
    {
        double bestDiscount = 0;
        foreach (string couponCode in couponCodes)
        {
            double discount = 0;
            switch (couponCode)
            {
                case "SAVE5":
                    discount = Math.Min(5, fare); // Maximum $5 discount
                    break;
                case "HALFOFF":
                    discount = fare * 0.5;        // 50% off
                    break;
                case "WELCOME10":
                    discount = Math.Min(10, fare); // Maximum $10 discount
                    break;
                default:
                    Console.WriteLine($"Invalid coupon code: {couponCode}");
                    break;
            }
            bestDiscount = Math.Max(bestDiscount, discount); // Choose the best discount
        }
        return bestDiscount;
    }
}
