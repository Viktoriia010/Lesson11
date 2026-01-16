using Newtonsoft.Json;
namespace Lesson11;

internal class Program
{
    private static string _path = "person.json";
    
    //private static string _path = @"C:\test\person.json";


    static void Main(string[] args)
    {
        //List<Person> people = new List<Person>()
        //{
        //    new Person()
        //    {
        //        Name = "Taras",
        //        Age = 5
        //    },
        //    new Person()
        //    {
        //        Name = "Sofia",
        //        Age = 15
        //    },
        //    new Person()
        //    {
        //        Name = "Ivan",
        //        Age = 25
        //    }
        //};
        //string json = JsonConvert.SerializeObject(people);
        //File.WriteAllText("people.json", json);
        //Person person = new Person()
        //{
        //    Name = "John",
        //    Age = 20
        //};
        //string json = JsonConvert.SerializeObject(person);
        //File.WriteAllText(_path, json);

        //string data = File.ReadAllText(_path);
        //Person? personFromJson = JsonConvert.DeserializeObject<Person>(data);
        //Console.WriteLine(personFromJson);
        string _path2 = "person2.json";
        PersonCMs p = new PersonCMs(_path2);
        p.addPersonToFile(new Person() { Name = "Sonia", Age = 22});
        p.addPersonToFile(new Person() { Name = "Ivan", Age = 20});

        p.showAllPersons();

        bool remove = p.removePersonToFile(4);

        p.showAllPersons();

    }
}
