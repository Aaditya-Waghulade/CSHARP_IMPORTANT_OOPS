using System;
using System.Collections.Generic;
using System.Text;

namespace Arrays
{
    public class StringSortings

    {
      public  static void Main(string[] args)
        {
            String[] arr = ["Vaibhav","Hari", "Aadi"];
            arr.Sort();
            Console.WriteLine("This is the sorted Array: ");

            foreach(String s in arr)
            {
                Console.WriteLine(s);
            }
        }
    }
}
