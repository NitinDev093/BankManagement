using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagement.AccountLogin
{
    internal class TransictionHistory
    {
        public static void trasictionHistory(string result)
        {
            string path1 = @"E:/BankData/AccountHolderDetails/TransictionHistory.txt";
            List<TransictionModel> trList=new List<TransictionModel>();
            if (File.Exists(path1))
            {
                string existingData=File.ReadAllText(path1);
                if (!string.IsNullOrWhiteSpace(existingData))
                {
                    trList = JsonConvert.DeserializeObject<List<TransictionModel>>(existingData);
                }
            }
            var Transactions = trList.Where(t => t.AccountNumber == result).ToList();
                Console.WriteLine("your transiction Record Is:");
                foreach (var i in Transactions)
                {
                    Console.WriteLine($"Name: {i.Name}, Account Number: {i.AccountNumber}, " +
                          $"Withdrawal: {i.WidthDrawalAmount}, RemaningBalance: {i.ToatalBalance}, " +
                          $"Date: {i.TransactionDate}");
                }
            
        }
    }
}
