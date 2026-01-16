using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;


namespace Lesson11;

internal class PersonCMs
{
    public string PathToFile { get; private set; }
    
    public PersonCMs(string pathToFile)
    {
        PathToFile = pathToFile;
    }
    public void addPersonToFile(Person person)
    {
        if (!File.Exists(PathToFile))
        {
            File.WriteAllText(PathToFile, "[]");
        }
        List<Person> people = new List<Person>();
        string data = File.ReadAllText(PathToFile);
        people = JsonConvert.DeserializeObject<List<Person>>(data);
        people.Add(person);
        File.WriteAllText(PathToFile, JsonConvert.SerializeObject(people));
    }
    public void showAllPersons()
    {
        string data = File.ReadAllText(PathToFile);
        List<Person> people = JsonConvert.DeserializeObject<List<Person>>(data);
        foreach (var p in people)
            Console.WriteLine(p);
    }

    public bool removePersonToFile(int id)
    {
        string data = File.ReadAllText(PathToFile);
        List<Person> people = JsonConvert.DeserializeObject<List<Person>>(data);


        Person personToRemove = null;

        foreach (var person in people)
        {
            if (Person.Id == id)
            {
                personToRemove = person;
                break;
            }
        }

        if (personToRemove == null)
            return false;
        people.Remove(personToRemove);
        File.WriteAllText(PathToFile, JsonConvert.SerializeObject(people));
        return true;
    }
}
