using System;
using System.Collections.Generic;
using System.Text;

namespace Class_Programmes
{
    internal class AbstractCalculator1
    {
        // Here we will access the abstract class we have created
        //Now when you want to access the abstract class and its method then in the class where you want to access it you have to create its field in it as like we create the variables in the class.

        private string name;
        private int age;

        private AbstractCalculator abstractCalculator;

        public AbstractCalculator1()
        {
            name = "";
            age = 0;
        }

        public AbstractCalculator1(string name, int age, AbstractCalculator abstractCalculator)
        {
            this.name = name;
            this.age = age;
            this.abstractCalculator = abstractCalculator;
        }
        public void RandomMethod()
        {
            int a = 12;
            int b = 12;
            int c = abstractCalculator.Add(a, b);
            Console.WriteLine(c);

        }
    }
}
