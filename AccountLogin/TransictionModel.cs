using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagement.AccountLogin
{
    internal class TransictionModel
    {
        public string  Name{ get; set; }
        public string  AccountNumber{ get; set; }
        public decimal  ToatalBalance{ get; set; }
        public decimal  WidthDrawalAmount{ get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
