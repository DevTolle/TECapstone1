using System;
using System.Collections.Generic;
using System.Text;

namespace Capstone.Classes
{
    /// <summary>
    /// This class should contain all the "work" for catering system management
    /// </summary>
    public class CateringManager
    {
        public decimal currentBalance { get; private set; } = 0;
        public decimal SubTotal { get; set; } = 0;

        private readonly List<CateringItem> items = new List<CateringItem>();
        
        public void AddMoney (decimal depositAmount)
        {
                if (depositAmount + currentBalance > 1000)
                {
                    Console.WriteLine("Your balance cannot exceed $1,000.00.");
                }

                else
                {
                    currentBalance += depositAmount;
                }
        }



        public void OrderItem(string productID, string quantity, List<CateringItem> items)
        {
            bool idFound = false;
            int quantityInt = int.Parse(quantity);
            foreach (CateringItem item in items)
            {
                if (productID == item.Id )
                {
                    decimal totalPrice = item.ProductPrice * quantityInt;
                    SubTotal += totalPrice;
                    idFound = true;
                }
            }
            if (SubTotal > 0 && idFound == true)
            {
                Console.WriteLine($"Your current subtotal is {SubTotal}");
            }
            else
            {
                Console.WriteLine("That product ID doesn't exist, please try again.");
            }
            
        }



    }
}
