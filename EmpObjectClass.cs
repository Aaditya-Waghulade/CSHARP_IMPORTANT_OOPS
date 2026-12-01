using System;
using System.Collections.Generic;
using System.Text;

namespace Class_Programmes
{
    public class EmpObjectClass
    {

        public string Name { get; set; }
        public int Age { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is EmpObjectClass employee &&
                Name == employee.Name &&
                Age == employee.Age;
                }

        // Here we will get the both employees names from Main function like e1.Equals(e2). We will receive the e2 here in the object and if the e2 is the reference of the EmpObjectClass then it will return true. That means it will be called as the Hash Key.
        // For checking what we are inputs then check "EmpObjectClassMain" program
        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Age);
        }
    }
}
