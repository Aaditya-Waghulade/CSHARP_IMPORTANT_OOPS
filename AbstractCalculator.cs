using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Class_Programmes
{
    internal abstract class AbstractCalculator // creating the abstract class
    {
        // creating the method as there is no access modifier then it technically private
        // If class access modifier is internal then we can not access its public method outside of that class.

        static int Add(int a, int b) 
        {
            return a + b;
        }

        static int Sub(int a, int b)
        {
            return b - a;
        }
    }
}
