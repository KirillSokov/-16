using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practise16._4
{
    class Vector
    {
        private double[] coordinaty;

        public Vector(params double[] coords)
        {
            coordinaty = coords;
        }
        public double this[int index]
        {
            get => coordinaty[index];
            set => coordinaty[index] = value;
        }
        public static double operator *(Vector v1, Vector v2)
        {
            if (v1.coordinaty.Length != v2.coordinaty.Length)
            {
                Console.WriteLine("Векторы должны быть одинаковой длины");
                return -1;
            }
            double result = 0;
            for (int i = 0; i < v1.coordinaty.Length; i++)
                result += v1[i] * v2[i];

            return result;
        }
        public override string ToString()
        {
            return "[" + string.Join(", ", coordinaty) + "]";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            var v1 = new Vector(1, 2, 3);
            var v2 = new Vector(4, 5, 6, 9);
            Console.WriteLine(v1 * v2);
            v1[1] = 10;
            Console.WriteLine(v1);
        }
    }
}
