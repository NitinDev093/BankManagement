using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagement
{
    internal class RegestrationModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public string PinCode { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string Village { get; set; }
        public string FatherName { get; set; }
        public string Address { get; set; }
        public string AccountNumber {  get; set; }
        public decimal DepositAmount { get; set; } = 0.0m;
        public decimal WidthdrawAmount { get; set; }
    }
}
