using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banking_App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal mStartingBalance = 1000;
            CreateMethod(mStartingBalance);
            Deposit(ref mStartingBalance);
            Withdraw(ref mStartingBalance);
            CheckBalance(mStartingBalance);

            Console.WriteLine("Press any key to exit...");
        }

        private static void CheckBalance(decimal mStartingBalance)
        {
            Console.WriteLine("Current Balance: R"+mStartingBalance);
        }

        private static void Withdraw(ref decimal mStartingBalance)
        {

            Console.Write("Withdrawing R ");
            string sUserInput = Console.ReadLine();
           
            if (decimal.TryParse(sUserInput,out decimal mWithdraw)&&  mWithdraw > 0)
            {
                mStartingBalance -= mWithdraw ;
                Console.WriteLine("Withdrawal successful. New balance: R"+mStartingBalance.ToString("0.00"));
            }
            else if (mWithdraw > mStartingBalance)
            {
                Console.WriteLine("Withdrawal failed: Insufficient funds.");
            }
            else
            {
                Console.WriteLine("Withdrawal failed: Insufficient funds.");
            }
        }

        private static void Deposit(ref decimal mStartingBalance)
        {
            Console.Write("Amount to deposit: ");
            string sUserinput = Console.ReadLine();
            
            if (decimal.TryParse(sUserinput,out decimal mDeposit) && mDeposit > 0)
            {
                mStartingBalance += mDeposit;
                Console.WriteLine("Deposit  successful. New balance: R" + mStartingBalance.ToString("0.00"));
            }
            
            else
            {
                Console.WriteLine("Deposit failed: Invalid entry");
            }
            
        }

        private static void CreateMethod(decimal mStartingBalance)
        {
            Console.WriteLine("Account created. Starting balance: R"+mStartingBalance.ToString("0.00"));
        }
    }
}
