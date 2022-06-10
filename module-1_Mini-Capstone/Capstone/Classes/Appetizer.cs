using System;
using System.Collections.Generic;
using System.Text;

namespace Capstone.Classes
{
    public class Appetizer : CateringItem
    {
        public Appetizer(string classID, string id, string productName, decimal price, int itemInventory)
        {
            this.ClassID = classID;
            this.Id = id;
            this.ProductName = productName;
            this.ProductPrice = price;
            this.ItemInventory = itemInventory;
        }
        public override string ToString()
        { if (ItemInventory > 0)
            {
                return $"{ClassID} | {Id} | {ProductName} | {ProductPrice} | {ItemInventory} in stock";
            }
            else
            {
                return $"{ClassID} | {Id} | {ProductName} | {ProductPrice} | SOLD OUT";
            }
            
        }
    }
}
