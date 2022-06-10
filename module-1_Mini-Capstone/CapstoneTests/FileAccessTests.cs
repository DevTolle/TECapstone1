using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;
using Capstone.Classes;

namespace CapstoneTests
{
    [TestClass]
    public class FileAccessTests
    {
        [TestMethod]
        public void ImportAssignsProperClassNames()
        {
            //Arrange
            FileAccess access = new FileAccess();
            //Act
            List<CateringItem> catering = access.ImportFromCSV(@"C:/Catering/testcsv.csv");
            //Assert
            Assert.IsNotNull(catering);
            Assert.AreEqual("Appetizer", catering[0].ClassID);
        }
    }
}
