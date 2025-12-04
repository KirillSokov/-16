using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practise16._5
{
    public class Time
    {
        private int hours;
        private int minutes;
        private int seconds;
        public Time(int h, int m, int s)
        {
            hours = h;
            minutes = m;
            seconds = s;
        }
        public int this[int index]
        {
            get
            {
                switch (index)
                {
                    case 0:
                        return hours;
                    case 1:
                        return minutes;
                    case 2:
                        return seconds;
                    default:
                        return 0;
                }
            }
            set
            {
                switch (index)
                {
                    case 0:
                        hours = value;
                        break;
                    case 1:
                        minutes = value;
                        break;
                    case 2:
                        seconds = value;
                        break;
                }
            }
        }
        public static bool operator >(Time t1, Time t2)
        {
            if (t1.hours != t2.hours) return t1.hours > t2.hours;
            if (t1.minutes != t2.minutes) return t1.minutes > t2.minutes;
            return t1.seconds > t2.seconds;
        }
        public static bool operator <(Time t1, Time t2)
        {
            if (t1.hours != t2.hours) return t1.hours < t2.hours;
            if (t1.minutes != t2.minutes) return t1.minutes < t2.minutes;
            return t1.seconds < t2.seconds;
        }
        public override string ToString()
        {
            return $"{hours:D2},{minutes:D2},{seconds:D2}";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            var t1 = new Time(14, 35, 9);
            var t2 = new Time(9, 10, 5);
            Console.WriteLine(t1 > t2);
            Console.WriteLine(t1[1]);
            t1[2] = 59;
            Console.WriteLine(t1);
        }
    }
}
