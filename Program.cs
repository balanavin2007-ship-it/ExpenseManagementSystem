using System;
using System.Collections.Generic;
using System.IO;

namespace ConsoleApp1
{
    class Expense
    {
        public int Id;
        public string Category;
        public double Amount;
        public string Description;

        public Expense(int id, string category, double amount, string description)
        {
            Id = id;
            Category = category;
            Amount = amount;
            Description = description;
        }
    }

    class Program
    {
        static List<Expense> expenses = new List<Expense>();

        static string filePath = "Expenses.csv";

        static void Main(string[] args)
        {
            LoadExpenses();

            int choice = 0;

            do
            {
                try
                {
                    Console.WriteLine("\n===== EXPENSE MANAGEMENT SYSTEM =====");
                    Console.WriteLine("1. Add Expense");
                    Console.WriteLine("2. View Expenses");
                    Console.WriteLine("3. Delete Expense");
                    Console.WriteLine("4. Total Expenses");
                    Console.WriteLine("5. Save Expenses");
                    Console.WriteLine("6. Exit");

                    Console.Write("\nEnter your choice: ");
                    choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            AddExpense();
                            break;

                        case 2:
                            ViewExpenses();
                            break;

                        case 3:
                            DeleteExpense();
                            break;

                        case 4:
                            TotalExpenses();
                            break;

                        case 5:
                            SaveExpenses();
                            break;

                        case 6:
                            SaveExpenses();
                            Console.WriteLine("Thank you!");
                            break;

                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input! Enter numbers only.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }

            } while (choice != 6);
        }

        // ADD EXPENSE

        static void AddExpense()
        {
            try
            {
                Console.Write("Enter ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                foreach (Expense e in expenses)
                {
                    if (e.Id == id)
                    {
                        Console.WriteLine("ID already exists!");
                        return;
                    }
                }

                Console.Write("Enter Category: ");
                string category = Console.ReadLine();

                Console.Write("Enter Amount: ");
                double amount = Convert.ToDouble(Console.ReadLine());

                if (amount <= 0)
                {
                    Console.WriteLine("Amount must be greater than zero!");
                    return;
                }

                Console.Write("Enter Description: ");
                string description = Console.ReadLine();

                Expense expense = new Expense(id, category, amount, description);

                expenses.Add(expense);

                SaveExpenses();

                Console.WriteLine("Expense added successfully!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input!");
            }
        }

        // VIEW EXPENSES

        static void ViewExpenses()
        {
            Console.WriteLine("\n===== EXPENSE DETAILS =====");

            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses found.");
                return;
            }

            foreach (Expense expense in expenses)
            {
                Console.WriteLine("\nID: " + expense.Id);
                Console.WriteLine("Category: " + expense.Category);
                Console.WriteLine("Amount: Rs." + expense.Amount);
                Console.WriteLine("Description: " + expense.Description);
            }
        }

        // DELETE EXPENSE

        static void DeleteExpense()
        {
            try
            {
                Console.Write("Enter ID to delete: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Expense expense = expenses.Find(e => e.Id == id);

                if (expense != null)
                {
                    expenses.Remove(expense);

                    SaveExpenses();

                    Console.WriteLine("Expense deleted successfully!");
                }
                else
                {
                    Console.WriteLine("Expense not found!");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid ID!");
            }
        }

        // TOTAL EXPENSES

        static void TotalExpenses()
        {
            double total = 0;

            foreach (Expense expense in expenses)
            {
                total += expense.Amount;
            }

            Console.WriteLine("Total Expenses: Rs." + total);
        }

        // SAVE EXPENSES TO FILE

        static void SaveExpenses()
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (Expense expense in expenses)
                {
                    writer.WriteLine(
                        expense.Id + "," +
                        expense.Category + "," +
                        expense.Amount + "," +
                        expense.Description);
                }
            }

            Console.WriteLine("Data saved successfully!");
        }

        // LOAD EXPENSES FROM FILE

        static void LoadExpenses()
        {
            if (File.Exists(filePath))
            {
                using (StreamReader reader = new StreamReader(filePath))
                {
                    string line;

                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] data = line.Split(',');

                        if (data.Length == 4)
                        {
                            int id = Convert.ToInt32(data[0]);
                            string category = data[1];
                            double amount = Convert.ToDouble(data[2]);
                            string description = data[3];

                            Expense expense = new Expense(
                                id, category, amount, description);

                            expenses.Add(expense);
                        }
                    }
                }

                Console.WriteLine("Previous expenses loaded successfully!");
            }
            else
            {
                using (File.Create(filePath))
                {
                }

                Console.WriteLine("New expense file created!");
            }
        }
    }
}