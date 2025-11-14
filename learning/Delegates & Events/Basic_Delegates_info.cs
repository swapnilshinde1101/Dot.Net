using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace learning.Delegates___Events
{
    internal class Basic_Delegates_info

    {
        public delegate void MessageDelegates(string message);

        public void ShowMessage(string message)
        {
            Console.WriteLine("Message :- "+message);
        }

        //public static void Main(string[] args)
        //{
        //    Basic_Delegates_info basic_Delegates_Info = new Basic_Delegates_info();
        //    MessageDelegates messageDelegates = basic_Delegates_Info.ShowMessage;
        //    messageDelegates("dfw");

        //}

    }
}
