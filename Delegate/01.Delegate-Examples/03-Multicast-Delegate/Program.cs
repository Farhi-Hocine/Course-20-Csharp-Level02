using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_Multicast_Delegate
{
    internal class Program
    {
        delegate void del();
        static void Main(string[] args)
        {
            del MyDel = MethodOne;
            MyDel += MethodTwo;
            MyDel += MethodThree;

            MyDel -= MethodTwo;


            MyDel?.Invoke();


        }

        static void MethodOne()
        {
            Console.WriteLine("Hi I am method one .");
        }
        static void MethodTwo()
        {
            Console.WriteLine("Hi I am method Two .");
        }
        static void MethodThree()
        {
            Console.WriteLine("Hi I am method Three .");
        }
    }
}
