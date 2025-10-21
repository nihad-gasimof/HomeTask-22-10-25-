namespace HomeTask22102025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount nihad=new BankAccount("1234567890","Nihad",1234,5000);
            nihad.Deposit(2000);
            nihad.ChangePin(1234, 4321);
            nihad.Withdraw(1000, 4321);
            nihad.DisplayInfo();
        }
    }
}
