using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Numerics;
using System.Text;

namespace Arrays
{
    internal class Person:IComparable<Person>
    {
        public string Name { get; set; }
        public int Id { get; set; }

        public int CompareTo(Person? other)
        {
            if(this.Id >= other.Id)
            {
                return 1;
            }
            else
            {
                return -1;
            }
            
            
            
        }
    }
}
