using System;

namespace Lab3
{
    public class Hyperbola : Function
    {
        public Hyperbola(double a, double b) : base(a, b) { }

        public override double Calculate(double x)
        {
            double underRoot = (Math.Pow(x, 2) / Math.Pow(A, 2)) - 1;
            if (underRoot < 0) return double.NaN;
            return B * Math.Sqrt(underRoot);
        }
    }
}