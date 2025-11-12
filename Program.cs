namespace HW3_Operator_Overloading
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee Henry = new(1, "Henry", "Morgan", 145000);
            Employee Francua = new(2, "François", "l'Olonnais", 123000);
            Employee.ShowWork(Henry, Francua);

            Console.WriteLine(new string('_', 75) + "\n");

            Town London = new("London", 4320500);
            Town Paris = new("Paris", 6753000);
            Town.ShowWork(London, Paris);

            Console.WriteLine(new string('_', 75) + "\n");

            Bank_Account Charles = new("Charles", 0204747, 2432941.25m);
            Bank_Account Louis = new("Louis", 05091638, 9536758.99m);
            Bank_Account.ShowWork(Charles, Louis);
        }
    }
}
