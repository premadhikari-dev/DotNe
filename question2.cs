using System;

namespace premlab4
{
    class Box
    {
        private float w, h, d;

        public Box(float w, float h, float d)
        {
            this.w = w;
            this.h = h;
            this.d = d;
        }

        public float Volume()
        {
            return w * h * d;
        }

        public float SurfaceArea()
        {
            return 2 * (w * h + h * d + w * d);
        }
    }

    class question2
    {
        static void Main()
        {
            Box b1 = new Box(2, 3, 4);
            Box b2 = new Box(5, 6, 7);

            Console.WriteLine("Box1 Volume = " + b1.Volume());
            Console.WriteLine("Box1 Surface Area = " + b1.SurfaceArea());

            Console.WriteLine("Box2 Volume = " + b2.Volume());
            Console.WriteLine("Box2 Surface Area = " + b2.SurfaceArea());
        }
    }
}
