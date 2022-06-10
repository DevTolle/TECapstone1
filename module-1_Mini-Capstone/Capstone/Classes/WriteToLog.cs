using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Capstone.Classes;

namespace Capstone.Classes
{
    public class WriteToLog
    {
        public string filePath = @"C:\Catering\log.txt";

        public void WriteLogFileAddMoney(decimal depositAmount, decimal currentBalance)
        {
            using (StreamWriter writerAddMoney = new StreamWriter(filePath, true))
            {

                writerAddMoney.WriteLine($"{DateTime.Now} ADD MONEY: {depositAmount.ToString("C")} {currentBalance.ToString("C")} ");
            }
        }
        public void WriteLogFileOrderItem(int quantityInt, string productName, string productID, decimal itemSubTotal, decimal currentBalance)
        {
            using (StreamWriter writerOrderItem = new StreamWriter(filePath, true))
            {
                writerOrderItem.WriteLine($"{DateTime.Now} {quantityInt} {productName} {productID} {itemSubTotal.ToString("C")} {currentBalance.ToString("C")}");
            }
        } 
        public void WriteLogFileCompleteTransaction(decimal currentBalance)
        {
            using (StreamWriter writerCompleteTrans = new StreamWriter(filePath, true))
            {
                writerCompleteTrans.WriteLine($"{DateTime.Now} GIVE CHANGE: {currentBalance.ToString("C")} $0.00");
            }
        }
        
    }
}
