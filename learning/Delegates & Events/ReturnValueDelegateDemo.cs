using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace learning.Delegates___Events
{
    internal class ReturnValueDelegateDemo
    {
        public delegate  int CalcDelegate( int a, int b);

        public static int Addition( int a , int b)
        {
            int sum= a+b;
            return sum;
        }


        public int Sub(int a , int b)
        {
            int Subraction = a - b;
            return Subraction;
        }

        //public static void Main(string [] args)
        //{
        //    ReturnValueDelegateDemo demo = new ReturnValueDelegateDemo();

        //    // Assign methods to delegate
        //    CalcDelegate del = Addition; // static method
        //    del += demo.Sub;             // instance method (multicast)

        //    // Invoke delegate
        //    int result = del(10, 4);

        //    Console.WriteLine("Final Result (last returned): " + result);

        //}
    }
}
