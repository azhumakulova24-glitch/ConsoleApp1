using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Enter Meal Name:");
        string mealName = Console.ReadLine();
        Console.WriteLine("Enter Price per Meal:");
        double pricePerMeal = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter Quantity:");
        int quantity = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter Drink Price:");
        double drinkPrice = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter Number of Drinks:");
        int numberOfDrinks = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter First Letter of Table Zone:");
        char tableZone = Convert.ToChar(Console.ReadLine());
        Console.WriteLine("Is Combo Meal (true/false):");
        bool isComboMeal = Convert.ToBoolean(Console.ReadLine());
        double mealCost = pricePerMeal * quantity;
        double drinkCost = drinkPrice * numberOfDrinks;
        double totalCost = 0;
        totalCost += mealCost;
        totalCost += drinkCost;
        Console.WriteLine("Meal Name: " + mealName);
        Console.WriteLine("Price per Meal: " + pricePerMeal);
        Console.WriteLine("Quantity: " + quantity);
        Console.WriteLine("Drink Price: " + drinkPrice);
        Console.WriteLine("Number of Drinks: " + numberOfDrinks);
        Console.WriteLine("Table Zone: " + tableZone);
        Console.WriteLine("Is Combo Meal: " + isComboMeal);
        Console.WriteLine("Meal Cost: " + mealCost);
        Console.WriteLine("Drink Cost: " + drinkCost);
        Console.WriteLine("Total Cost: " + totalCost);
    }
}
