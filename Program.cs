// =====================================================
// Codac Logistics Delivery & Fuel Auditor
// This program collects driver information, validates
// distance, tracks fuel expenses, analyzes performance,
// and prints an audit report.
// =====================================================

using System;

class Program
{
    static void Main()
    {
        // =========================
        // TASK 1: DRIVER PROFILE
        // =========================

        // string for driver's name
        Console.Write("Enter Driver's Full Name: ");
        string driverName = Console.ReadLine();

        // decimal for monetary value
        Console.Write("Enter Weekly Fuel Budget: ");
        decimal fuelBudget = decimal.Parse(Console.ReadLine());

        // double for distance measurement
        double totalDistance = 0;

        // validation loop (distance must be 1–5000)
        while (true)
        {
            Console.Write("Enter Total Distance Traveled (km): ");
            totalDistance = double.Parse(Console.ReadLine());

            if (totalDistance >= 1 && totalDistance <= 5000)
                break;
            else
                Console.WriteLine("❌ Invalid distance. Must be between 1 and 5000 km.");
        }

        // =========================
        // TASK 2: FUEL EXPENSE TRACKING
        // =========================

        decimal[] fuelExpenses = new decimal[5];
        decimal totalFuelSpent = 0;

        for (int i = 0; i < fuelExpenses.Length; i++)
        {
            Console.Write($"Enter fuel expense for Day {i + 1}: ");
            fuelExpenses[i] = decimal.Parse(Console.ReadLine());

            // accumulate total
            totalFuelSpent += fuelExpenses[i];
        }

        // =========================
        // TASK 3: PERFORMANCE ANALYSIS
        // =========================

        // average daily expense
        decimal averageExpense = totalFuelSpent / fuelExpenses.Length;

        // efficiency calculation
        double efficiency = totalDistance / (double)totalFuelSpent;

        string efficiencyRating;

        if (efficiency > 15)
            efficiencyRating = "High Efficiency";
        else if (efficiency >= 10)
            efficiencyRating = "Standard Efficiency";
        else
            efficiencyRating = "Low Efficiency / Maintenance Required";

        // budget status
        bool isUnderBudget = totalFuelSpent <= fuelBudget;

        // =========================
        // TASK 4: AUDIT REPORT
        // =========================

        Console.WriteLine("\n========== CODAC LOGISTICS AUDIT REPORT ==========");
        Console.WriteLine($"Driver Name: {driverName}\n");

        Console.WriteLine("Fuel Expenses Breakdown:");
        for (int i = 0; i < fuelExpenses.Length; i++)
        {
            Console.WriteLine($"Day {i + 1}: ₱{fuelExpenses[i]}");
        }

        Console.WriteLine("\n============== SUMMARY ==============");
        Console.WriteLine($"Total Fuel Spent: ₱{totalFuelSpent}");
        Console.WriteLine($"Average Daily Expense: ₱{averageExpense:F2}");
        Console.WriteLine($"Fuel Efficiency Rating: {efficiencyRating}");
        Console.WriteLine($"Stayed Under Budget: {isUnderBudget}");
        Console.WriteLine("=====================================");
    }
}
