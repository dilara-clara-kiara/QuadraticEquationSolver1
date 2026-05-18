using System;

namespace QuadraticEquationSolver
{
    public class QuadraticResult
    {
        public int RootCount { get; set; }
        public double? Root1 { get; set; }
        public double? Root2 { get; set; }
    }

    public class Solver
    {
        public QuadraticResult Solve(double a, double b, double c)
        {
            if (a == 0)
            {
                throw new ArgumentException(" 'a' katsayısı 0 olamaz, denklem ikinci dereceden olmaz.");
            }

            double delta = (b * b) - (4 * a * c);
            var result = new QuadraticResult();

            if (delta < 0)
            {
                result.RootCount = 0;
                result.Root1 = null;
                result.Root2 = null;
            }
            else if (delta == 0)
            {
                result.RootCount = 1;
                result.Root1 = -b / (2 * a);
                result.Root2 = null;
            }
            else
            {
                result.RootCount = 2;
                result.Root1 = (-b + Math.Sqrt(delta)) / (2 * a);
                result.Root2 = (-b - Math.Sqrt(delta)) / (2 * a);
            }

            return result;
        }}}