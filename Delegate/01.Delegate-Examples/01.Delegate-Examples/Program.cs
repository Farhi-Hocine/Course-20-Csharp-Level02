using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01.Delegate_Examples
{
    internal class Program
    {
        // We create a delegate that have the same signature of the three methods
        // بما أن هذا المندوب سيكون ممثل لهذه  الدوال ، يجب أن تكون له نفس البصمة  
        public delegate string del(string s);

        // the compiler create a subclass from the baseclass "Delegate"
        static void Main(string[] args)
        {
            // We always have the habit of passing a parameter of type data (variables , const data ) , the delegate allows to pass 
            // a function as parameter .

            // Know we tell the delegate to take the behavior of the passed function 
            del Translator = new del(EnglishToSpanish); // Pointing to method .

            // There are two ways to invoke the delegate.

            string result;

            // first method 

            result = Translator("Hi");

            // Second Method
            result = Translator.Invoke("Hi");

            Console.WriteLine(result);

        }

        static string EnglishToFrench(string input)
        {
            return "Bonjour";
        }
        static string EnglishArabic(string input)
        {
            return "مرحبا";
        }
        static string EnglishToSpanish(string input)
        {
            return "Halo";
        }
    }
}


