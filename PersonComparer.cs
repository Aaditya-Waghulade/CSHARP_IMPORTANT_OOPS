using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Arrays
{
    public class PersonComparer : IComparer<Person>
    {
        int IComparer<Person>.Compare(Person? x, Person? y)
        {
            Console.WriteLine("Comparer");
            if (x.Id > y.Id)
            {
                return 1;
            }
            else if(x.Id < y.Id)
            {
                return -1;

            }
            else
            {
                return 0;
            }
        }
    }
}
