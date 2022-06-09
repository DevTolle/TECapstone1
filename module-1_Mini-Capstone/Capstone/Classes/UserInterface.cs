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

        public UserInterface()
        {
            
        }

        public void RunMainMenu()
        {
            bool done = false;
            List<string> inventory = access.ImportFromCSV(@"C:\Catering\cateringsystem.csv");

            while (!done)
            {
                Console.WriteLine("(1) Display Catering Items");

                Console.WriteLine("(2) Order");

                Console.WriteLine("(3) Quit");
                string userOption = Console.ReadLine();
                if (userOption == "1")
                {
                    for (int i = 0; i < inventory.Count; i++)
                    {
                        Console.WriteLine(inventory[i]);
                    }
                    Console.WriteLine();
                }
                else if (userOption == "2")
                {
                    Console.WriteLine("(1) Add Money");

                    Console.WriteLine("(2) Select Products");

                    Console.WriteLine("(3) Complete Transaction");
                    
                    Console.WriteLine("Current Account Balance: " + catering.currentBalance.ToString("C"));

                    string userOption2 = Console.ReadLine();

                    if (userOption2 == "1")
                    {
                        Console.WriteLine("Please enter the amount you'd like to deposit.");
                        string depositInput = Console.ReadLine();
                        decimal depositAmount = decimal.Parse(depositInput);
                        catering.AddMoney(depositAmount);
                        Console.WriteLine("Your new balance is: " + catering.currentBalance.ToString("C"));
                    }

                    else if (userOption2 == "2")
                    {
                        // Call method to Order Items
                    }

                    else if (userOption2 == "3")
                    {
                        // Complete the transaction
                    }


                    /*
                    string stringInventory = inventory.ToString();
                    string[] arrayInventory = stringInventory.Split("|");
                    string classID = arrayInventory[0];
                    string productID = arrayInventory[1];
                    string productName = arrayInventory[2];
                    decimal price = decimal.Parse(arrayInventory[3]);

                    Console.WriteLine("Please enter the Product ID for the product you'd like to order.");
                    string productIDInput = Console.ReadLine();
                    Console.WriteLine("Please enter the quantity of product you'd like to order.");
                    string quantityInput = Console.ReadLine();
                    */
                }
                else if (userOption == "3")
                {
                    done = true;
                }
            }
        }
        
    }
}

