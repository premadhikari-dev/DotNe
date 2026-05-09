using System;

namespace premlab4
{
    class Time
    {
        int h, m, s;

        public Time(int h, int m, int s)
        {
            this.h = h;
            this.m = m;
            this.s = s;
        }

        public Time Add(Time t)
        {
            int sec = s + t.s;
            int min = m + t.m + sec / 60;
            int hr = h + t.h + min / 60;

            sec %= 60;
            min %= 60;

            return new Time(hr, min, sec);
        }

        public Time Subtract(Time t)
        {
            int total1 = h * 3600 + m * 60 + s;
            int total2 = t.h * 3600 + t.m * 60 + t.s;

            int diff = total1 - total2;

            int hr = diff / 3600;
            int min = (diff % 3600) / 60;
            int sec = diff % 60;

            return new Time(hr, min, sec);
        }

        public void Display()
        {
            Console.WriteLine($"{h:D2}:{m:D2}:{s:D2}");
        }
    }

    class question6
    {
        static void Main()
        {
            Time t1 = new Time(2, 45, 50);
            Time t2 = new Time(1, 20, 30);

            Time t3 = t1.Add(t2);
            Console.Write("Addition: ");
            t3.Display();

            Time t4 = t1.Subtract(t2);
            Console.Write("Subtraction: ");
            t4.Display();
        }
    }
}
