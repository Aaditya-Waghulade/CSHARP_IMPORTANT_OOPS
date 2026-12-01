using System;
using System.Collections.Generic;
using System.Text;

namespace Class_Programmes
{
    internal class EmpObjectClassMain
    {
        public static void Main(string[] args)
        {
            EmpObjectClass e1 = new EmpObjectClass()
            {
                Name = "Aaditya",
                Age = 22
            };

            EmpObjectClass e2 = new EmpObjectClass()
            {
                Name = "Aaditya",
                Age = 22
            };

            Console.WriteLine(e1.Equals(e2));
        }
    }
}
