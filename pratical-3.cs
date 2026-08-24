using System;
using System.Collections.Generic;

// Custom Exception
public class InvalidExpenseException : Exception
{
    public InvalidExpenseException(string message) : base(message)
    {
    }
}

// Expense Class
public class Expense
{
    public string Category { get; set; }
    public double Amount { get; set; }

    public Expense(string category, double amount)
    {
        Category = category;
        Amount = amount;
    }

    public void Display()
    {
        Console.WriteLine("Category : " + Category);
        Console.WriteLine("Amount   : ₹" + Amount);
        Console.WriteLine("--------------------------");
    }
}

class Program
{
    static List<Expense> expenses = new List<Expense>();

    // Add Expense
    static void AddExpense(string category, double amount)
    {
        if (amount <= 0)
        {
            throw new InvalidExpenseException("Expense amount must be greater than zero.");
        }

        expenses.Add(new Expense(category, amount));
        Console.WriteLine("Expense Added Successfully!");
    }

    // View Expenses
    static void ViewExpenses()
    {
        if (expenses.Count == 0)
        {
            Console.WriteLine("No expenses available.");
            return;
        }

        Console.WriteLine("\n------ Expense List ------");
        foreach (Expense expense in expenses)
        {
            expense.Display();
        }
    }

    // Calculate Total Expense
    static void TotalExpense()
    {
        double total = 0;

        foreach (Expense expense in expenses)
        {
            total += expense.Amount;
        }

        Console.WriteLine("Total Expense = ₹" + total);
    }

    static void Main(string[] args)
    {
        int choice;

        do
        {
            Console.WriteLine("\n===== Expense Tracker =====");
            Console.WriteLine("1. Add Expense");
            Console.WriteLine("2. View Expenses");
            Console.WriteLine("3. Total Expense");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input! Please enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    try
                    {
                        Console.Write("Enter Category: ");
                        string category = Console.ReadLine();

                        Console.Write("Enter Amount: ");
                        double amount = Convert.ToDouble(Console.ReadLine());

                        AddExpense(category, amount);
                    }
                    catch (InvalidExpenseException ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Please enter a valid numeric amount.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Unexpected Error: " + ex.Message);
                    }
                    break;

                case 2:
                    ViewExpenses();
                    break;

                case 3:
                    TotalExpense();
                    break;

                case 4:
                    Console.WriteLine("Thank you for using Expense Tracker!");
                    break;

                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;
            }

        } while (choice != 4);
    }
}