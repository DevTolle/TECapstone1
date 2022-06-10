using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Capstone;

namespace Capstone.Classes
{
    /// <summary>
    /// This class should contain any and all details of access to files
    /// </summary>
    public class FileAccess
    {
        // All external data files for this application should live in this directory.
        // You will likely need to create this directory and copy / paste any needed files.
        private const string DataDirectory = @"C:\Catering";

        // These files should be read from / written to in the DataDirectory
        private const string CateringFileName = @"cateringsystem.csv";
        private const string ReportFileName = @"totalsales.txt";
        public string filePath = @"C:\Catering\cateringsystem.csv";
        
        public List<CateringItem> ImportFromCSV(string filePath)
        {
            List<CateringItem> inventory = new List<CateringItem>();
            int itemInventory = 10;
            using (StreamReader reader = new StreamReader(filePath))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    string[] arrayInventory = line.Split("|");
                    string classID = arrayInventory[0];
                    string productID = arrayInventory[1];
                    string productName = arrayInventory[2];
                    decimal price = decimal.Parse(arrayInventory[3]);
                   

                    if (classID == "A")
                    {
                        classID = "Appetizer";
                        inventory.Add(new Appetizer(classID, productID, productName, price, itemInventory));
                    }

                    else if (classID == "B")
                    {
                        classID = "Beverage";
                        inventory.Add(new Beverage(classID, productID, productName, price, itemInventory));
                    }
                    else if (classID == "E")
                    {
                        classID = "Entree";
                        inventory.Add(new Entree(classID, productID, productName, price, itemInventory));
                    }
                    else if (classID == "D")
                    {
                        classID = "Dessert";
                        inventory.Add(new Dessert(classID, productID, productName, price, itemInventory));
                    }
                    
                }
            } 
            return inventory;
        } 

    }
}
