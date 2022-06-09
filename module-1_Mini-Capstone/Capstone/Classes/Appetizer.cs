using System;
using System.Collections.Generic;
using System.Text;

namespace Capstone.Classes
{
    public class Appetizer : CateringItem
    {
        public Appetizer(string classID, string id, string productName, decimal price)
        {
            this.ClassID = classID;
            this.Id = id;
            this.ProductName = productName;
            this.ProductPrice = price;   
        }
        public override string ToString()
        {
            return $"{ClassID} | {Id} | {ProductName} | {ProductPrice}";
        }
    }
}
