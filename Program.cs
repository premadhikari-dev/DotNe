using System;

namespace premlab4
{
    class Circle
    {
        private float radius;

        public Circle(float r)
        {
            radius = r;
        }

        public double FindArea()
        {
            return Math.PI * radius * radius;
        }

        public double FindCircumference()
        {
            return 2 * Math.PI * radius;
        }
    }

    class MyCircle
    {
        static void Main()
        {
            Console.Write("Enter radius: ");
            float r = float.Parse(Console.ReadLine());

            Circle c = new Circle(r);

            Console.WriteLine("Area = " + c.FindArea());
            Console.WriteLine("Circumference = " + c.FindCircumference());
        }
    }
}
