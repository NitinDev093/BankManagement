using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.IO;
using BankManagement.AccountLogin;

namespace BankManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string confirm;
            Console.WriteLine("Press::1::For Open Free Account====");
            Console.WriteLine("Press::2::For Login In Your Account");
            do
            {
                Console.WriteLine("Enter Your Choice");
                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        OpenNewAccountRegestration accountopen=new OpenNewAccountRegestration();
                        accountopen.SetRegestration();
                    break;


                    case 2:
                        string result=UserLogin.userlogin();
                        if (result!=null) {
                            Console.WriteLine("Press::1::For Deposit Amount In Your Account");
                            Console.WriteLine("Press::2::For Withdraw Amount In Your Account");
                            Console.WriteLine("Press::3::For Transction History");
                            Console.WriteLine();
                            Console.WriteLine("---Enter your Choice---");
                            int option = Convert.ToInt32(Console.ReadLine());
                            switch (option)
                            {
                                case 1:
                                    DepositAmount.depositamount(result);
                                        Console.WriteLine("Press::1::For Check Balance");
                                        Console.WriteLine("Press::2::For Exit");
                                        Console.WriteLine();
                                        Console.WriteLine("Enter Your Choice");
                                        int opt = Convert.ToInt32(Console.ReadLine());
                                        switch (opt)
                                        {
                                            case 1:
                                                CheckBalance.Amount(result);
                                                Console.WriteLine("Press::1::For Exit");
                                                int op = Convert.ToInt32(Console.ReadLine());
                                            switch (op)
                                            {
                                                case 1:
                                                    ExitProgram.exit();
                                                    break;
                                                default:
                                                    Console.WriteLine("Wrong Choice");
                                                break;
                                            }
                                                break;
                                            case 2:
                                                ExitProgram.exit();
                                                break;
                                            default:
                                                Console.WriteLine("Wrong Choice");
                                            break;
                                        }
                                    
                                    break;
                                case 2:
                                    WithDrawBalance.withdrawamount(result);
                                    Console.WriteLine("Press::1::For Exit");
                                    int opn = Convert.ToInt32(Console.ReadLine());
                                    switch (opn)
                                    {
                                        case 1:
                                            ExitProgram.exit();
                                            break;
                                        default:
                                            Console.WriteLine("Wrong Choice");
                                        break;
                                    }
                                    break;
                                case 3:
                                    TransictionHistory.trasictionHistory(result);
                                    Console.WriteLine("Press::1::For Exit");
                                    int opnn = Convert.ToInt32(Console.ReadLine());
                                    switch (opnn)
                                    {
                                        case 1:
                                            ExitProgram.exit();
                                            break;
                                        default:
                                            Console.WriteLine("Wrong Choice");
                                        break;
                                    }
                                    break;
                                default:
                                    Console.WriteLine("Wrong Choice");
                                break;
                            }
                        }
                        break;


                    default:
                        Console.WriteLine("Please Enter Valid Input");
                        break;
                }
                Console.WriteLine();
                Console.WriteLine("Would You Like More Service::Yes||No");
                confirm = Console.ReadLine().ToLower().ToString();

            } while (confirm == "yes");
            Console.WriteLine("Last activity on :");
            Console.WriteLine("{0:f}", DateTime.Now);
        }
    }
}
