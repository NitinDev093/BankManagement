using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace BankManagement
{
    internal class UserLogin
    {
       public static string userlogin()
        {
            List<RegestrationModel> regList=new List<RegestrationModel>();
            Console.WriteLine("Please Enter Your Account Number To login In Your Bank");
            string accountinput=Console.ReadLine();
            string path= @"E:/BankData/AccountHolderDetails/AccoutData.txt";
            if (File.Exists(path))
            {
                string existingdata=File.ReadAllText(path);
                if (!string.IsNullOrWhiteSpace(existingdata))
                {
                    regList = JsonConvert.DeserializeObject<List<RegestrationModel>>(existingdata);
                    RegestrationModel regModel= regList.FirstOrDefault(acc => acc.AccountNumber == accountinput);
                    if (regModel != null)
                    {
                        Console.WriteLine("====Login Successfull====");
                        Console.WriteLine("Welcome :"+regModel.FirstName);
                        return regModel.AccountNumber;
                    }
                    else
                    {
                        Console.WriteLine("Invalid Account Number");
                    }
                    return null;
                }
            }
            return null;
        }
        //-------------------//
    }
}
