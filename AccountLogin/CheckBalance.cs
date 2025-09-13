using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagement.AccountLogin
{
    internal class CheckBalance
    {
        public static void Amount(string result)
        {
            List<RegestrationModel> regList = new List<RegestrationModel>();
            string path = @"E:/BankData/AccountHolderDetails/AccoutData.txt";
            if (File.Exists(path))
            {
                string existingData = File.ReadAllText(path);
                if (!string.IsNullOrWhiteSpace(existingData))
                {
                    regList = JsonConvert.DeserializeObject<List<RegestrationModel>>(existingData);
                    RegestrationModel regModel = regList.FirstOrDefault(acc => acc.AccountNumber == result);
                    if (regModel != null)
                    {
                        Console.WriteLine("Your Total Balance Is:"+regModel.DepositAmount);
                    }
                }
            }
        } 
    }
}
