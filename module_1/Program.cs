using System;

namespace Module_1
{
    public interface ICheckPoint
    {
        bool Check(double x1, double x2);
    }

    public class HalfSpace
    {
        protected double a1, a2, a3, b;

        public HalfSpace() { }

        public HalfSpace(double a1, double a2, double a3, double b)
        {
            SetCoefs(a1, a2, a3, b);
        }

        public virtual void SetCoefs(double a1, double a2, double a3, double b)
        {
            this.a1 = a1;
            this.a2 = a2;
            this.a3 = a3;
            this.b = b;
        }

        public virtual void Show()
        {
            Console.WriteLine($"Півпростір: {a1}*x1 + {a2}*x2 + {a3}*x3 <= {b}");
        }

        public virtual bool Check(double x1, double x2, double x3)
        {
            return (a1 * x1 + a2 * x2 + a3 * x3) <= b;
        }
    }

    public class HalfSquare : Pivprostir, ICheckPoint
    {
        public HalfSquare() : base() { }

        public HalfSquare(double a1, double a2, double b) : base(a1, a2, 0, b)
        {
        }

        public void SetCoefs(double a1, double a2, double b)
        {
            base.SetCoefs(a1, a2, 0, b);
        }

        public override void Show()
        {
            Console.WriteLine($"Півплощина: {a1}*x1 + {a2}*x2 <= {b}");
        }

        public bool Check(double x1, double x2)
        {
            return base.Check(x1, x2, 0); 
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("--- Півпростір ---");
            HalfSpace p1 = new HalfSpace(2, -1, 3, 10);
            p1.Show();

            Console.WriteLine("Введіть координати точки (x1, x2, x3):");
            Console.Write("x1 = ");
            double x1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("x2 = ");
            double x2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("x3 = ");
            double x3 = Convert.ToDouble(Console.ReadLine());

            if (p1.Check(x1, x2, x3))
            {
                Console.WriteLine("Точка належить півпростору.");
            }
            else
            {
                Console.WriteLine("Точка НЕ належить півпростору.");
            }

            Console.WriteLine("\n--- Півплощина ---");
            HalfSquare p2 = new HalfSquare(4, 5, 20);
            p2.Show();

            Console.WriteLine("Введіть координати точки (x1, x2):");
            Console.Write("x1 = ");
            double px1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("x2 = ");
            double px2 = Convert.ToDouble(Console.ReadLine());

            if (p2.Check(px1, px2))
            {
                Console.WriteLine("Точка належить півплощині.");
            }
            else
            {
                Console.WriteLine("Точка НЕ належить півплощині.");
            }

            Console.ReadLine();
        }
    }
}