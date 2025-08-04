using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bankaccountWithD
{
    class BalanceAccount
    {
        private double balance;

        public BalanceAccount(double Initialbalance)
        {
            Initialbalance = balance;
            Console.WriteLine(Initialbalance);
        }
        public void DepositeBalance(double amount)
        {
            if (amount > 0)
            {

                balance += amount;
                Console.WriteLine(balance);
            }
        }
        public bool WithdrawalBalance(double amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                return true;
            }
            Console.WriteLine(balance);
            return false;
        }
        public double GetBalance()
        {
            Console.WriteLine(balance);
            return balance;
            
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            BalanceAccount obj = new BalanceAccount(10000);
            obj.DepositeBalance(2000);
            obj.WithdrawalBalance(1000);
            obj.GetBalance();
        }
    }
}
