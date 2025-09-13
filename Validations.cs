using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BankManagement
{
    internal class Validations
    {
        //Alphabet validation...
        public static string ValidateAlphabets(string input)
        {
            Regex regexObj = new Regex(RegexFactory.Name);
            if (regexObj.IsMatch(input))
            {
                return input;
            }

            bool isValid;
            do
            {
                    Console.WriteLine(MessageFactory.isValidValue);
                    input = Convert.ToString(Console.ReadLine());
                    isValid = regexObj.IsMatch(input);
            } while (!isValid);
            return input;
        }
        //Email validation...
        public static string ValidateEmail(string input)
        {
            Regex regexObj = new Regex(RegexFactory.Email);
            if (regexObj.IsMatch(input))
            {
                return input;
            }
            bool isValid;
            do
            {
                Console.WriteLine(MessageFactory.isValidValue);
                input = Convert.ToString(Console.ReadLine());
                isValid = regexObj.IsMatch(input);
            } while (!isValid);
            return input;
        }
        //Number validation...
        public static string ValidateNumber(string input)
        {
            Regex regexObj = new Regex(RegexFactory.Number);
            if (regexObj.IsMatch(input))
            {
                return input;
            }
            bool isValid;
            do
            {
                Console.WriteLine(MessageFactory.isValidValue);
                input = Convert.ToString(Console.ReadLine());
                isValid = regexObj.IsMatch(input);
            } while (!isValid);
            return input;
        }
    }
}
