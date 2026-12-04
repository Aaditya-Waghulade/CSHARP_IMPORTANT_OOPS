using System;
using System.Collections.Generic;
using System.Text;

namespace Arrays
{
    internal class PersonMain
    {

        static void Main(string[] args)
        {
            Person[] persons = [
                new Person(){
                    Name = "Aaditya",
                    Id = 30
                },
                new Person(){
                    Name = "Bob",
                    Id = 20
                },
                new Person(){
                    Name = "Maya",
                    Id = 22
                }
                ];

            Array.Sort(persons, new PersonComparer());

            foreach(Person person in persons)
            {
                Console.WriteLine(person.Name);
            }
        }
    }
}
