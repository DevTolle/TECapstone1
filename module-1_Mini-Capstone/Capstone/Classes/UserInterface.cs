using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Capstone;

namespace Capstone.Classes
{
    /// <summary>
    /// This class provides all user communications, but not much else                                                                                                       .
    /// All the "work" of the application should be done elsewhere
    /// </summary>
    public class UserInterface
    {
        private FileAccess access = new FileAccess();
        private CateringManager catering = new CateringManager();
        private WriteToLog logger = new WriteToLog();

        public UserInterface()
        {
            
        }

        public void RunMainMenu()
        {
            bool done = false;
            List<CateringItem> inventory = access.ImportFromCSV(@"C:\Catering\cateringsystem.csv");

            while (!done)
            {
                Console.WriteLine("(1) Display Catering Items");

                Console.WriteLine("(2) Order");

                Console.WriteLine("(3) Quit");
                Console.WriteLine();
                string userOption = Console.ReadLine();
                if (userOption == "1")
                {
                    foreach (CateringItem item in inventory)
                    {
                        Console.WriteLine(item);
                    }
                    Console.WriteLine();
                }
                else if (userOption == "2")
                {
                    RunPurchaseMenu(inventory);
                    
                }
                else if (userOption == "3")
                {
                    // Giving and ending message to the log file that indicates session has ended
                    
                    done = true;
                }
            }
        }

        public void RunPurchaseMenu(List<CateringItem> inventory)
        {
            bool done = false;

            while (!done)
            {
                Console.WriteLine("(1) Add Money");

                Console.WriteLine("(2) Select Products");

                Console.WriteLine("(3) Complete Transaction");

                Console.WriteLine("Current Account Balance: " + catering.CurrentBalance.ToString("C"));

                Console.WriteLine();

                string userOption2 = Console.ReadLine();

                if (userOption2 == "1")
                {
                    Console.WriteLine("Please enter the amount you'd like to deposit.");
                    string depositInput = Console.ReadLine();
                    decimal depositAmount = decimal.Parse(depositInput);
                    catering.AddMoney(depositAmount);
                    Console.WriteLine("Your new balance is: " + catering.CurrentBalance.ToString("C"));
                    Console.WriteLine();
                }

                else if (userOption2 == "2")
                {
                    // Call method to Order Items
                    Console.WriteLine("Please enter the Product ID for the product you'd like to order.");
                    string productIDInput = Console.ReadLine();
                    productIDInput = productIDInput.ToUpper();
                    Console.WriteLine("Please enter the quantity of product you'd like to order.");
                    string quantityInput = Console.ReadLine();
                    catering.OrderItem(productIDInput, quantityInput, inventory);
                    Console.WriteLine();
                }

                else if (userOption2 == "3")
                {
                    catering.CompleteTransaction();
                    // Fixes the bug of tracking the balance as we interact with the program
                    done = true;

                }
            }
        }
          
    }
}

