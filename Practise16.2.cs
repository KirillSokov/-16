using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practise16._2
{
    class Score
    {
        private int math;
        private int russian;
        private int physics;

        public int this[string subject]
        {
            get
            {
                switch (subject)
                {
                    case "Математика":
                        return math;
                    case "Русский":
                        return russian;
                    case "Физика":
                        return physics;
                    default:
                        return 0;
                }
            }
            set
            {
                switch (subject)
                {
                    case "Математика":
                        math = value; break;
                    case "Русский":
                        russian = value; break;
                    case "Физика":
                        physics = value; break;
                }
            }
        }
        public override string ToString()
        {
            return $"Математика: {math}, Русский: {russian}, Физика: {physics}";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            var s = new Score();
            s["Математика"] = 5;
            s["Русский"] = 4;
            Console.WriteLine(s["Математика"]);
            Console.WriteLine(s);
        }
    }
}
