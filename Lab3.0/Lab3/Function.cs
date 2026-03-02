using System;

namespace Lab3
{
    public abstract class Function
    {
        public double A { get; set; }
        public double B { get; set; }

        public Function(double a, double b)
        {
            A = a;
            B = b;
        }

        // Абстрактний метод для обчислення y = f(x)
        public abstract double Calculate(double x);
    }
}