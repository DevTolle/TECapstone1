using Capstone.Classes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace CapstoneTests
{
    [TestClass]
    public class CateringManagerTest
    {
        [TestMethod]
        public void AddMoneyShouldStoreAmount()
        {
            // Arrange 
            CateringManager catering = new CateringManager();
            // Act
            decimal result = catering.AddMoney(50.0m);
            // Assert
            Assert.AreEqual(result, catering.CurrentBalance);
        }

        [TestMethod]
        public void OrderItemShouldCalculateCorrectTotals()
        {
            //Arrange
            Appetizer app = new Appetizer("B", "B3", "Developer Tears", 2.55m, 10);
            List<CateringItem> itemsTest = new List<CateringItem>() { app };
            CateringManager catering = new CateringManager();
            //Act
            catering.AddMoney(25.0m);
            catering.OrderItem("B3", "2", itemsTest);
            //Assert
            Assert.AreEqual(19.90m, catering.CurrentBalance);
            Assert.AreEqual(5.10m, catering.PurchaseSubTotal);
           
        }

    }
}
