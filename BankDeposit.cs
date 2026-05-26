using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW17_Generics
{
    public class BankDeposit<T>
    {
        private T NumberID {  get; set; }
        private string Name { get; set; }
        private double Balance {  get; set; }
        private string password;

        public void SetPassword()
        {
            Console.WriteLine("Установите пароль: ");
            string pass = Console.ReadLine();
            if (password == null || password.Length == 0)
                this.password = pass;
            else
                Console.WriteLine("Пароль уже установлен!");
        }

        public void SetIDAndBalance()
        {
            Console.WriteLine("Введите ID пользователя:");
            T numberID = (T)Convert.ChangeType(Console.ReadLine(), typeof(T));
            this.NumberID = numberID;
            Console.WriteLine("Введите ФИО пользователя:");
            string name = Console.ReadLine();
            this.Name = name;
            Console.WriteLine("Введите баланс счета: ");
            double balance = Convert.ToDouble(Console.ReadLine());
            this.Balance = balance;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Введите пароль: ");
            string pass = Console.ReadLine();
            if (pass == password)
            {
                Console.WriteLine($"Номер счета: {NumberID}");
                Console.WriteLine($"Имя владельца: {Name}");
                Console.WriteLine($"Текущий баланс: {Balance:F2} руб.");
            }
            else
                Console.WriteLine("Неправильно введен пароль!");
        }

    }
}
