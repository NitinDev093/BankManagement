using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BankManagement
{
    public class RegexFactory
    {
        public readonly static string Email = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        public readonly static string Name = @"^[A-Za-z\s]+$";
        public readonly static string Number = @"^[0-9]+$";
    }
}
