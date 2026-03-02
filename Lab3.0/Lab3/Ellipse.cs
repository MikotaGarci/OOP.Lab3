using System;

namespace Lab3
{
    public class Ellipse : Function
    {
        public Ellipse(double a, double b) : base(a, b) { }

        public override double Calculate(double x)
        {
            double underRoot = 1 - (Math.Pow(x, 2) / Math.Pow(A, 2));
            if (underRoot < 0) return double.NaN; // Якщо корінь з від'ємного числа
            return B * Math.Sqrt(underRoot);
        }
    }
}