using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace learning.Delegates___Events
{
    public delegate void NotifyDelegate(string msg);

    internal class Events
    {
        //public delegate void NotifyDelegate(string msg);

    }
     public class Publisher
    {
        // Event using the delegate
          public event NotifyDelegate OnNotify;

         public void SendNotification()
        {
            // Raise the event
            if (OnNotify != null)
            {
                OnNotify("Hello Buddy! Event Triggered.");
            }
        }
    }

    public class Subscriber
    {
        public void HandleNotification(string msg)
        {
            Console.WriteLine("Subscriber Received: " + msg);
        }
    }

    class Program
    {
        static void Main()
        {
            Publisher pub = new Publisher();
            Subscriber sub = new Subscriber();

            // Subscribe to event
            pub.OnNotify += sub.HandleNotification;

            // Trigger event
            pub.SendNotification();

            Console.ReadLine();
        }
    }


}
