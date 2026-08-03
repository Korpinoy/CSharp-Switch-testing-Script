using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C
{
    internal class switcher
    {
        static void Main(string[] args)
        {
            int i = 3;

            switch (i)
            {
                case 1:
                    Console.WriteLine("Value is 1");
                    break;
                case 2:
                    Console.WriteLine("Value is 2");
                    break;
                case 3:
                    Console.WriteLine("Value is 3");
                    break;
                case 4:
                    Console.WriteLine("Value is 4");
                    break;
                case 5:
                    Console.WriteLine("Value is 5");
                    break;
                default:
                    Console.WriteLine("Value is 0 or more than 5");
                    break;
            }

            Console.ReadKey();
        }
    }
}
