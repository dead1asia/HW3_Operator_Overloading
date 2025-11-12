using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW3_Operator_Overloading
{
    internal class Bank_Account(string name, int pass, decimal money)
    {
        public string ClientName { get; set; } = name;
        public int Password { get; set; } = pass;
        public decimal MoneyAmount { get; set; } = money;

        public static Bank_Account operator +(Bank_Account account, decimal amount)
        {
            if (amount < 0) throw new ArgumentException("Отрицательное значение");
            return new Bank_Account(account.ClientName, account.Password, account.MoneyAmount + amount);
        }
        public static Bank_Account operator -(Bank_Account account, decimal amount)
        {
            if (amount < 0) throw new ArgumentException("Отрицательное значение");
            return new Bank_Account(account.ClientName, account.Password, account.MoneyAmount - amount);
        }
        public static bool operator ==(Bank_Account account1, Bank_Account account2)
        {
            if (account1.Password == account2.Password)
                return true;
            else
                return false;
        }
        public static bool operator !=(Bank_Account account1, Bank_Account account2)
        {
            if (account1.Password != account2.Password)
                return true;
            else
                return false;
        }
        public static bool operator >(Bank_Account account1, Bank_Account account2)
        {
            if (account1.MoneyAmount > account2.MoneyAmount)
                return true;
            else
                return false;
        }
        public static bool operator <(Bank_Account account1, Bank_Account account2)
        {
            if (account1.MoneyAmount < account2.MoneyAmount)
                return true;
            else
                return false;
        }
        public override bool Equals(object? obj)
        {
            if (obj is not Bank_Account secondClient)
                return false;

            return Password == secondClient.Password;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Password);
        }
        public static void ShowWork(Bank_Account account1, Bank_Account account2 = null)
        {
            #region Populationchanges
            Console.WriteLine($"{new string('-', 20)} checking money amount changes {new string('-', 20)}");
            Console.WriteLine($"Old {account1.ClientName} money amount: {account1.MoneyAmount}");
            Console.WriteLine("Add money by 8192");
            var newAmount = account1 + 8192;
            Console.WriteLine($"New {account1.ClientName} money amount: {newAmount.MoneyAmount}");
            Console.WriteLine("Subtract money by 2657");
            var substractAmount = newAmount - 2657;
            Console.WriteLine($"New {account1.ClientName} money amount: {substractAmount.MoneyAmount}\n");
            #endregion

            #region comparison operators
            Console.WriteLine($"{new string('-', 20)} checking comparison operators {new string('-', 20)}");
            Console.WriteLine($"Is {account2.Password} pass == {account1.Password} pass: {account2 == account1}");
            Console.WriteLine($"{account1.Password} pass != {account2.Password} pass: {account1 != account2}\n");
            Console.WriteLine($"Is {account2.ClientName} money > than {account1.ClientName}: {account2 > account1}");
            Console.WriteLine($"Is {account1.ClientName} money > than {account2.ClientName}: {account1 > account2}");
            #endregion
        }
    }
}
