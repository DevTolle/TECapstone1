using System;
using System.Collections.Generic;
using System.Text;

namespace Capstone.Classes
{
    /// <summary>
    /// This represents a single catering item in your system
    /// </summary>
    /// <remarks>
    /// This class MUST be abstract
    /// This class MUST be inherited by at least 2 other classes
    /// Those other classes MUST be used in your program.
    /// </remarks>
    public abstract class CateringItem
    {

        public string ClassID { get; set; }
        public string Id { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public int ItemInventory { get; set; } = 10;
        public bool SoldOut
        {
            get
            {
                if (ItemInventory == 0)
                {
                    return true;
                } else
                {
                    return false;
                }
            }
        }
        

       



    }
}
