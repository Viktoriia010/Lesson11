using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson11;

internal class Person
{
    public string Name { get; set; }
    public short Age { get; set; }

    
    public static int Id { get; private set; }


    public Person()
    {
        Name = "default";
        Age = 0;
        ++Id;
    }
    public Person(string name, short age)
    {
        Name = name;
        Age = age;
        ++Id;

    }
    public override string ToString()
    {
        return $"Id: {Id} Name: {Name}. Age: {Age}";
    }
}
