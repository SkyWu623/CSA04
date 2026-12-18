using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSD04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("輸入一元二次方程式 二次向係數");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("輸入一元二次方程式 一次向係數");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine("輸入一元二次方程式 常數項係數");
            int c = int.Parse(Console.ReadLine());
            if(a==0)
            {
                Console.WriteLine("此方程式不是一元二次方程式");
                Console.ReadKey();
                return;
            }
            Equation eq = new Equation();
            (double S1, double S2) = eq.Calculate(a, b, c);
            double sqrt_x1 = (a*Math.Sqrt(S1))+b*S1+c;
            double sqrt_x2 = (a*Math.Sqrt(S2))+b*S2+c;
            if(!double.IsNaN(S1) && !double.IsNaN(S2))
            {
                Console.WriteLine($"S1: {S1:F2}, S2: {S2:F2}");
            }
            else
            {
                Console.WriteLine("This equation has one or more solution is invalid.");
            }
            Console.ReadKey();
        }
    }
    public class Equation
    {
        public (double, double)Calculate(int a, int b,int c)
        {
            double disc = (double)b*b - 4 * a * c;
            if(disc < 0)
            {
                return (double.NaN, double.NaN);
            }
            double sqrtDisc = Math.Sqrt(disc);
            double S1 = (-b + sqrtDisc) / (2.0 * a);
            double S2 = (-b - sqrtDisc) / (2.0 * a);
            return (S1, S2);
        }
    }
}
