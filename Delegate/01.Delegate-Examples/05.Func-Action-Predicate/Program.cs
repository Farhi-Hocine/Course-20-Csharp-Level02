using System;
using Func;
using Action;
using Predicate;

namespace _05.Func_Action_Predicate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Test Func :");
            FuncClass.TestFunc();

            Console.WriteLine("Test Action :");
            ActionClass.TestAction();

            Console.WriteLine("Test Predicate :");
            PredicateClass.TestPredicate();

        }


    }
}

namespace Func
{
    internal class FuncClass
    {
        // Func is simply a generic delegate


        static internal void TestFunc()
        {
            // the code below is equivalent to : public delegate TResult Func<in T1, in T2, out TResult>(T1 arg1, T2 arg2);
            /*  Or
                definition: public delegate T Func<T>(T a , T b);
                instancition: Func<int> del1 = ....;
            */

            Func<int, int, int> del1 = (int x, int y) => x + y;
            Func<string> del2 = () => "Del2";

            Console.WriteLine(del1(5, 10));
            Console.WriteLine(del2());

            

        }


    }
}

namespace Action
{
    internal class ActionClass
    {
        // Action is also a way to deal with delegate
        // Action Does not return a value or something , It takes just inputs and perform an action without returning any Value .


        static internal void TestAction()
        {
            
            /*  we can write it like this :
             *  
                definition: public delegate Void Action<T>(T a , T b , T c);
                instancition: Func<int> del1 = ....;
            */

            Action<int, int, int> del1 = (int x, int y, int z) => Console.WriteLine(x + y + z);
            Action<string> del2 = (string input) => Console.WriteLine(input);

            del1(10,20,30);
            del2("Hocine");

        }


    }
}

namespace Predicate
{
    internal class PredicateClass
    {
        // Predicate is also a way to deal with delegate
        // Predicate takes only one input and always return boolean .
        // It is commonly utilized for verification


        static internal void TestPredicate()
        {


            Predicate<int> del1 = (int x) => x%2 ==0; // check whether the number is even
            Predicate<string> del2 = (string input) => String.IsNullOrEmpty(input);

            Console.WriteLine(del1(10));
            Console.WriteLine(del2("Hocine"));

        }


    }
}
