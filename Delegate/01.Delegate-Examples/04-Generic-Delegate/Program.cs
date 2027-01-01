using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_Generic_Delegate
{

    internal class Program
    {
        delegate T MyDelegate<T>(T obj);
        static void Main(string[] args)
        {
            MyDelegate<int> Del = (int x) => x * 2;

            Console.WriteLine(Del(10));
        }

      
    }

}
