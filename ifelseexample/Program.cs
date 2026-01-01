using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ifelseexample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*  synatx for if else ......
           if (condition)
           {
           Statement
           }
           else
           {
           Statement
           }
           */
            //int 1i= 10;//variable can't strats with integer.if you write variable starts with integer.it will throw the error
            Console.WriteLine("enter i vaalue");
            int i = int.Parse(Console.ReadLine());
            Console.WriteLine("enter j vslue");
            int j = int.Parse(Console.ReadLine());
            if (i > j)
            {
                Console.WriteLine("i is grater");
            }
            else
            {
                Console.WriteLine("j is grater");
            }
            Console.ReadLine();

        }
    }
}
