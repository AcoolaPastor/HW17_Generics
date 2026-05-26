using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW17_Generics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Аккаунт Ромы (целочисленный ID");
            BankDeposit<int> roma = new BankDeposit<int>();
            roma.SetPassword();
            roma.SetIDAndBalance();
            roma.ShowInfo();

            Console.WriteLine("Аккаунт Даниила (строковый ID");
            BankDeposit<string> daniil = new BankDeposit<string>();
            daniil.SetPassword();
            daniil.SetIDAndBalance();
            daniil.ShowInfo();
        }
    }
}
