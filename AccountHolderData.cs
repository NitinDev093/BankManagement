using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagement
{
    internal class AccountHolderData
    {
        public static void AccountData(RegestrationModel rgModel)
        {
            List<RegestrationModel> regList = new List<RegestrationModel>();
            string path = @"E:/BankData";
            DirectoryInfo dir=new DirectoryInfo(path);
            dir.Create();
            dir.CreateSubdirectory("AccountHolderDetails");
            string path1 = @"E:/BankData/AccountHolderDetails/AccoutData.txt";
            if (File.Exists(path1))
            {
                string existingData=File.ReadAllText(path1);
                if (!string.IsNullOrWhiteSpace(existingData))
                {
                    regList=JsonConvert.DeserializeObject<List<RegestrationModel>>(existingData);
                }
            }
            regList.Add(rgModel);
            string updateJson=JsonConvert.SerializeObject(regList,Formatting.Indented);
            File.WriteAllText(path1, updateJson);
            Console.WriteLine("Your Account Created SuccessFully!!");
            Console.WriteLine("Your AccountNumber Is:"+rgModel.AccountNumber);
            Console.WriteLine("Thank You For Open Account In Our Bank !!");
        }
    }
}
