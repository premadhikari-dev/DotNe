using System;

namespace premlab4
{
    class Distance
    {
        private int feet;
        private int inch;

        public Distance(int f, int i)
        {
            feet = f;
            inch = i;
        }

        public Distance AddDistance(Distance d)
        {
            int f = feet + d.feet;
            int i = inch + d.inch;

            if (i >= 12)
            {
                f++;
                i -= 12;
            }

            return new Distance(f, i);
        }

        public void Display()
        {
            Console.WriteLine(feet + " feet " + inch + " inches");
        }
    }

    class MyDistance
    {
        static void Main()
        {
            Distance d1 = new Distance(5, 8);
            Distance d2 = new Distance(3, 9);

            Distance d3 = d1.AddDistance(d2);

            d3.Display();
        }
    }
}
