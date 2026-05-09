using System;

namespace premlab4
{
    static class Demo
    {
        static int x;

        static Demo()
        {
            x = 100;
            Console.WriteLine("Static Constructor Called");
        }

        public static void Show()
        {
            Console.WriteLine("Value of x = " + x);
        }
    }

    class question4
    {
        static void Main()
        {
            Demo.Show();
        }
    }
}
