using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagement.AccountLogin
{
    internal class DepositAmount
    {
        public static void depositamount(string result)
        {
            List<RegestrationModel> regList = new List<RegestrationModel>();
            string path = @"E:/BankData/AccountHolderDetails/AccoutData.txt";
            if (File.Exists(path))
            {
                string existingData = File.ReadAllText(path);
                if (!string.IsNullOrWhiteSpace(existingData))
                {
                    regList = JsonConvert.DeserializeObject<List<RegestrationModel>>(existingData);
                    RegestrationModel regModel = regList.FirstOrDefault(acc=>acc.AccountNumber==result);
                    if (regModel!=null)
                    {
                        Console.WriteLine("Enter Amount To deposite in your Account");
                        string ammount = Console.ReadLine();
                        decimal ammountinput = Convert.ToDecimal(ammount);
                        regModel.DepositAmount=regModel.DepositAmount+ ammountinput;
                        Console.WriteLine("Deposite Successfull");

                        //TransitionRecore Start
                        string path1 = @"E:/BankData/AccountHolderDetails/TransictionHistory.txt";
                        List<TransictionModel> trList = new List<TransictionModel>();
                        TransictionModel trModel = new TransictionModel();
                        if (File.Exists(path1))
                        {
                            string existData= File.ReadAllText(path1);
                            if (!string.IsNullOrWhiteSpace(existData))
                            {
                                trList = JsonConvert.DeserializeObject<List<TransictionModel>>(existData);
                            }
                        }
                        trModel.Name = regModel.FirstName;
                        trModel.AccountNumber = regModel.AccountNumber;
                        trModel.ToatalBalance = regModel.DepositAmount;
                        trModel.WidthDrawalAmount = regModel.WidthdrawAmount;
                        trModel.TransactionDate = DateTime.Now;
                        trList.Add(trModel);
                        string data = JsonConvert.SerializeObject(trList, Formatting.Indented);
                        File.WriteAllText(path1, data);
                        //TransitionRecore End

                        string updateJson = JsonConvert.SerializeObject(regList,Formatting.Indented);
                        File.WriteAllText(path,updateJson);
                    }
                    else
                    {
                        Console.WriteLine("Invalid Account Number");
                    }
                }
            }
        }


    }
}
