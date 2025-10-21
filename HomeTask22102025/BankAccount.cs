using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeTask22102025
{
    internal class BankAccount
    {
        private string _accountNumber;
        public string AccountNumber
        {get
            {
                return _accountNumber;
            }
            init
            {
                _accountNumber = value;
            }
        }
        private string _ownerName;
        public string OwnerName
        {
            get
            {
                return _ownerName;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Owner name boş ola bilmez!");
                }
                else
                {
                    _ownerName = value;
                }
            }
        }
        private double _balance;
        public double Balance
        {
            get
            {
                return _balance;
            }
        }
        private int _pin;
        public int pin
        {
            get {
                return _pin;
            }
           private set
            {
                if (value < 10000 &&value>999)
                {
                    _pin = value;
                }
                else
                {
                    Console.WriteLine("Pin 4 reqemli olmalidir");
                }
            }
        }

        public BankAccount(string accountnumber, string ownername, int pin, double balance)
        {
            if (balance < 0)
            {
                _balance = 0;
            }
            else
            {
                _balance = balance;
            }
            AccountNumber = accountnumber;
            OwnerName = ownername;
            this.pin = pin;
            _balance = balance;
            Console.WriteLine("Hesab ugurla yaradildi");
        }
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                _balance += amount;
                Console.WriteLine($"Balans ugurla elave edildi,Balansiniz: {Balance}");
            }
            else
            {
                Console.WriteLine("Invalid Amount");
            }
        }
        public void Withdraw(double amount,int pin)
        {
            if (this.pin != pin)
            {
                Console.WriteLine("Incorrect Pin");
                return;
            }
            else
            {
                if (amount>Balance)
                {
                    Console.WriteLine("Insufficient balance");
                    return;
                }
                _balance-=amount;
                Console.WriteLine("Withdrawal successful!");
            }
        }
        public void ChangePin(int oldpin,int newPin)
        {
            if (this.pin!=oldpin)
            {
                Console.WriteLine("Incorrect Old Pin");
                return;
            }
            if (newPin==oldpin)
            {
                Console.WriteLine("New Pin can not be the same");
                return;
            }
            this.pin=newPin;
            Console.WriteLine("Pin change succsesfully");
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Account Number: {AccountNumber}, Owner Name: {OwnerName}, Balance: {Balance}");
        }
    }
}
