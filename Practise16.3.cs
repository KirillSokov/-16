using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practise16._3
{
    class Money
    {
        public int Z { get; set; }
        public int C { get; set; }

        public Money(int z, int c)
        {
            Z = z;
            C = c;
        }

        public static Money operator +(Money m1, Money m2)
        {
            int z = m1.Z + m2.Z;
            int c = m1.C + m2.C;
            for (int i = 0; c >= 100; i++)
            {
                z++;
                c -= 100;
            }
            return new Money(z, c);
        }

        public static bool operator !=(Money m1, Money m2)
        {
            bool s = m1.Z == m2.Z & m1.C == m2.C ? false : true;
            return s;
        }
        public static bool operator ==(Money m1, Money m2)
        {
            bool s = m1.Z == m2.Z & m1.C == m2.C ? true : false;
            return s;
        }

        public override string ToString()
        {
            return $"{Z} рублей, {C} копеек";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            var m1 = new Money(10, 50);
            var m2 = new Money(5, 75);
            Console.WriteLine(m1 + m2);
            Console.WriteLine(m1 == new Money(10, 50));

        }
    }
}
