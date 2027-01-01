using Examples;
using System;
using System.Collections.Generic;
using static Examples.Second_Example;


namespace Main
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>() { 10, 20, 5, 22, 11, 7, 3 };
            // A method can now be passed as a parameter thanks to the use of delegates 
            List<int> result = GetFilteredValues(list, 12, IsLess);

            
            // Print Result
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }


            // Another way of optimization we use the lambda expression to pass a method 
            // lambda expression means creating a method without name and return type (the return type is detected by the compiler)
            MyDel del1 = (int x, int y) => x > y;

            result = GetFilteredValues(list, 8, del1);

            // Print Result
            Console.WriteLine("Second Result using lambda expression");
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }


    }
}

namespace Examples
{
    internal class First_Example
    {
        // You are a developer and your manager asked you to write function that return values greater than 10

        internal static List<int> GetValuesGreanterThan10(List<int> list)
        {
            List<int> result = new List<int>();
            foreach (int value in list)
            {
                if (value > 10)
                {
                    result.Add(value);
                }
            }

            return result;
        }

        // Your manager told you again to write another function that return values greagter than 15
        internal static List<int> GetValuesGreanterThan15(List<int> list)
        {
            List<int> result = new List<int>();
            foreach (int value in list)
            {
                // You change only this value from 10 to 15 and the rest of code remain the same.
                if (value > 15)
                {
                    result.Add(value);
                }
            }

            return result;
        }
        // Your manager told you again to write another function that return values greagter than 15
        internal static List<int> GetValuesGreanterThan20(List<int> list)
        {
            List<int> result = new List<int>();
            foreach (int value in list)
            {
                // You change only this value from 15 to 20 and the rest of code remain the same.
                if (value > 20)
                {
                    result.Add(value);
                }
            }

            return result;
        }

        // Notice that in each time we need a new value to compare , we create a new method and the only thing that changes is the compared
        // value , the rest remain the same .
        // in these cases , usually we Optimise this behavior by creating  one method and passing the compared value as  parameter .

        internal static List<int> GetValuesGreanterThan(List<int> list, int X)
        {
            List<int> result = new List<int>();
            foreach (int value in list)
            {

                if (value > X)
                {
                    result.Add(value);
                }
            }

            return result;
        }

    }

    internal class Second_Example
    {

        // After you optimise the code by replacing the three methods by one method "GetValuesGreaterThan" ,Now your manager wants 
        // to filter values where : Sometimes we prefer large values while other times we select small ones

        // So we create method for Large values (greater than)
        internal static List<int> GetValuesGreanterThan(List<int> list, int X)
        {
            List<int> result = new List<int>();
            foreach (int value in list)
            {

                if (value > X)
                {
                    result.Add(value);
                }
            }

            return result;
        }

        // So we create method for small values (less than)
        internal static List<int> GetValuesLessThan(List<int> list, int X)
        {
            List<int> result = new List<int>();
            foreach (int value in list)
            {

                if (value < X)
                {
                    result.Add(value);
                }
            }

            return result;
        }

        // Your manager told you to search for a way to optimise this code in one method .
        // We notice that we have the same remark in the first example (the code is basicaly the same in the two methods) the only difference
        // is in the if statement expression ( > X  or < X )
        // If ther is a way to pass the boolean expression as a prameter , you can solve the problem 
        // Here we need the delegate , Think of a delegate as a way to store a reference to a method which allow us to pass behavior .

        // So first we create our two methods

        internal static bool IsGreater(int value, int X)
        {
            return value > X;
        }
        internal static bool IsLess(int value, int X)
        {
            return value < X;
        }

        // Second we create the delegate that match the signature of this two methods

        internal delegate bool MyDel(int value, int X);

        // We create the optimized code 

        internal static List<int> GetFilteredValues(List<int> list, int X, MyDel Comparator)
        {
            List<int> result = new List<int>();
            foreach (int value in list)
            {
                // we use the delegate here
                if (Comparator(value, X))
                {
                    result.Add(value);
                }
            }

            return result;
        }




    }



}
