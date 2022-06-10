using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Capstone.Classes
{
    /// <summary>
    /// This class should contain all the "work" for catering system management
    /// </summary>
    public class CateringManager
    {
        public decimal CurrentBalance { get; private set; } = 0;
        public decimal ItemSubTotal { get; set; } = 0;
        public decimal PurchaseSubTotal { get; set; } = 0;
        
        public List<CateringItem> items = new List<CateringItem>();

        public List<string> receipt = new List<string>();

        WriteToLog logger = new WriteToLog();

        public decimal AddMoney(decimal depositAmount)
        {
            if (depositAmount + CurrentBalance > 1000)
            {
                Console.WriteLine("Your balance cannot exceed $1,000.00.");
            }

            else
            {
                CurrentBalance += depositAmount;
                logger.WriteLogFileAddMoney(depositAmount, CurrentBalance);
            }
            return CurrentBalance;
        }

        public void OrderItem(string productID, string quantity, List<CateringItem> items)
        {
            try
            {
                bool idFound = false;
                decimal totalPrice = 0;
                int quantityInt = int.Parse(quantity);
                foreach (CateringItem item in items)
                {
                    if (CurrentBalance > 0)
                    {
                        if (productID == item.Id)
                        {

                            if (quantityInt > item.ItemInventory)
                            {
                                if (item.ItemInventory == 0)
                                {
                                    Console.WriteLine("Sorry, this item is sold out.");
                                }
                                else
                                {
                                    Console.WriteLine($"Sorry, you can only order 10 of each item. We currently have {item.ItemInventory} in stock.");
                                }
                                return;
                            }
                            totalPrice = item.ProductPrice * quantityInt;
                            ItemSubTotal += totalPrice;
                            PurchaseSubTotal += ItemSubTotal;
                            idFound = true;
                            if (CurrentBalance < ItemSubTotal)
                            {
                                Console.WriteLine("Insufficient Funds: Please add money then try again.");
                                return;
                            }
                            CurrentBalance -= ItemSubTotal;
                            item.ItemInventory -= quantityInt;
                            receipt.Add($"{quantityInt.ToString().PadRight(5)} {item.ClassID.ToString().PadRight(10)} {item.ProductName.ToString().PadRight(15)} {item.ProductPrice.ToString("C").PadRight(10)} {ItemSubTotal.ToString("C")}");
                            logger.WriteLogFileOrderItem(quantityInt, item.ProductName, productID, ItemSubTotal, CurrentBalance);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Insufficient Funds: Please add money then try again.");
                        return;
                    }
                }
                if (ItemSubTotal > 0 && idFound == true)
                {
                    Console.WriteLine($"The cost of your selection is {ItemSubTotal.ToString("C")}");
                    
                    ItemSubTotal = 0;

                    Console.WriteLine($"Your current subtotal is {PurchaseSubTotal.ToString("C")}");
                    Console.WriteLine($"Your new balance is {CurrentBalance.ToString("C")}");
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("That product ID doesn't exist, please try again.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("You didn't type in a number, please try again.");
            }
            catch (IOException ex)
            {
                Console.WriteLine(ex.Message);
            }

        }

        public void CompleteTransaction()
        {
            if (CurrentBalance == 0)
            {
                Console.WriteLine("Sorry, cannot complete transaction.");
                return;
            }
         
            else
            {
                foreach (string item in receipt)
                {
                    Console.WriteLine(item);
                }
                Console.WriteLine();
                Console.WriteLine("Total: " + PurchaseSubTotal.ToString("C"));
                Console.WriteLine();
                Console.WriteLine($"Your change is {CurrentBalance.ToString("C")}");
                Console.WriteLine();
                logger.WriteLogFileCompleteTransaction(CurrentBalance);
                CurrentBalance = 0;
            }
        }

    }
}
