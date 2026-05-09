using System;

namespace premlab4
{
    struct Company
    {
        public string name, address, phone;
        public double salary;
    }

    class question5
    {
        static void Main()
        {
            Company c;

            Console.Write("Enter Name: ");
            c.name = Console.ReadLine();

            Console.Write("Enter Address: ");
            c.address = Console.ReadLine();

            Console.Write("Enter Phone: ");
            c.phone = Console.ReadLine();

            Console.Write("Enter Salary: ");
            c.salary = double.Parse(Console.ReadLine());

            Console.WriteLine("\n--- Details ---");
            Console.WriteLine(c.name);
            Console.WriteLine(c.address);
            Console.WriteLine(c.phone);
            Console.WriteLine(c.salary);
        }
    }
}
