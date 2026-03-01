using G_NET_26_OOP_2;
using G_NET_26_OOP_3;
using System.Numerics;

namespace G_NET_26_OOP_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions
            #region Q1
            //Q1 : What is the difference between static binding and dynamic binding? When does each one happen?
            //A1 : - Static Binding : (Early Binding) Resolved at compile time , the compiler knows exactly which method or property to call, Triggered by Overloading, method hiding .
            //     - Dynamic Binding : (Late Binding) Resolved at runtime , the CLR determines which method to call while the program is running,Triggered by (virtual/override) .
            #endregion
            #region Q2
            //Q2 : What is the difference between method overloading and method overriding?
            //A2 : - Method Overloading : (Same name, different parameters),Defining multiple methods with the same name but different signatures in the same class.
            //     - Method Overriding : (Redefine parent behavior in child),A child class provides its own implementation of a method already defined in the parent class.
            #endregion
            #region Q3
            //Q3 : What keywords are used for Method Overriding? What does each one mean ?
            //A3 : - virtual : (This method can be overridden), Placed in the parent class to allow child classes to override it.
            //     - override : (I am replacing the parent's version), Placed in the child class to provide a new implementation.
            #endregion
            #endregion

            #region Part 02 : Practical (Extending the Movie Ticket Booking System)

            Cinema cinema = new Cinema("Star Cinema", "IMAX Pro X");
            cinema.OpenCinema();

            StandardTicket std = new StandardTicket("Inception", 150m, "A-5");
            VIPTicket vip = new VIPTicket("Avengers", 200m, true);
            IMAXTicket imax = new IMAXTicket("Dune", 180m, false);

            Console.WriteLine("\n========== SetPrice Test ==========");
            std.SetPrice(150m);               
            std.SetPrice(100m, 1.5m);       

            cinema.AddTicket(std);
            cinema.AddTicket(vip);
            cinema.AddTicket(imax);
            cinema.PrintAllTickets();

            BookingHelper.ProcessTicket(vip);

            cinema.CloseCinema();
            #endregion
        }
    }
}
