using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BankManagement
{
    internal class OpenNewAccountRegestration
    {
        private string firstname;
        private string lastname;
        private string email;
        private string mobilenumber;
        private string pincode;
        private string city;
        private string district;
        private string village;
        private string fathername;
        private string address;

        public void SetRegestration()
        {
            //FirstName Input
            Console.WriteLine("Please Enter First Name-");
            firstname = Console.ReadLine();
            string result1=Validations.ValidateAlphabets(firstname);
            //Console.WriteLine(result1);

            //LastName Input
            Console.WriteLine("Please Enter Last Name-");
            lastname = Console.ReadLine();
            string result2 = Validations.ValidateAlphabets(lastname);

            //Email Input
            Console.WriteLine("Please Enter Email-");
            email = Console.ReadLine();
            string result3 = Validations.ValidateEmail(email);

            //MobileNumber Input
            Console.WriteLine("Please Enter MobileNumber-");
            mobilenumber = Console.ReadLine();
            string result4 = Validations.ValidateNumber(mobilenumber);

            //PinNumber Input
            Console.WriteLine("Please Enter Pin Code Number-");
            pincode = Console.ReadLine();
            string result5 = Validations.ValidateNumber(pincode);

            //CityName Input
            Console.WriteLine("Please Enter City Name-");
            city = Console.ReadLine();
            string result6 = Validations.ValidateAlphabets(city);

            //DistrictName Input
            Console.WriteLine("Please Enter District Name-");
            district = Console.ReadLine();
            string result7 = Validations.ValidateAlphabets(district);

            //VillageName Input
            Console.WriteLine("Please Enter Village Name-");
            village = Console.ReadLine();
            string result8 = Validations.ValidateAlphabets(village);

            //FatherName Input
            Console.WriteLine("Please Enter father Name-");
            fathername = Console.ReadLine();
            string result9 = Validations.ValidateAlphabets(fathername);

            //Address Input
            Console.WriteLine("Please Enter Address Name-");
            address = Console.ReadLine();
            string result10 = Validations.ValidateAlphabets(address);


            RegestrationModel rgModel= new RegestrationModel();
            Random random = new Random();
            string accountnumber = "";
            for (int i = 0; i < 12; i++)
            {
                accountnumber += random.Next(0, 10);
            }
            rgModel.FirstName = Convert.ToString(result1);
            rgModel.LastName = Convert.ToString(result2);
            rgModel.Email = Convert.ToString(result3);
            rgModel.MobileNumber = Convert.ToString(result4);
            rgModel.PinCode = Convert.ToString(result5);
            rgModel.City = Convert.ToString(result6);
            rgModel.District = Convert.ToString(result7);
            rgModel.Village = Convert.ToString(result8);
            rgModel.FatherName = Convert.ToString(result9);
            rgModel.Address = Convert.ToString(result10);
            rgModel.AccountNumber=Convert.ToString(accountnumber);
            rgModel.DepositAmount =0.0m;
            AccountHolderData.AccountData(rgModel);
        }
    }
}
