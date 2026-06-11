using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp43
{
    class calculate
    {
        internal int add(int x, int y)
        {
            return x+ y;
        }
    }
    internal delegate int mydelegate(int p, int k);
    internal class Program
    {
        static void Main(string[] args)
        {
            calculate james = new calculate();
            mydelegate deepu =new mydelegate (james.add);
            int result = deepu(200, 300);
            Console.WriteLine(result);

        }
    }
}
