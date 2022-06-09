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
        public string ProductName { get; private set; }
        public decimal ProductPrice { get; private set; }
        public string Id { get; set; }
        public int Quantity { get; set; }
        

    }
}
