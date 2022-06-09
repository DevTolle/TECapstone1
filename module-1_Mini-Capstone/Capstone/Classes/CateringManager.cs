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



        public void OrderItem(string productID, int quantity)
        {


            for (int i = 0; i < 0; i++)
            {

            }
        }



    }
}
