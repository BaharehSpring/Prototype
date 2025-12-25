using JsonPrototype;
using System.Text.Json;

List<Person> people = new List<Person>();

people.Add(new Person("Ali Ahmadi", 20));
people.Add(new Person("Abbas Karami", 25));
people.Add(new Person("Sara Hosseini", 30));
people.Add(new Person("Saba  Bahari", 35));

var serializedData = JsonSerializer.Serialize(people);
List<Person> people1 = JsonSerializer.Deserialize<List<Person>>(serializedData);


Person P = new Person("Ali Ahmadi", 20);
Factory factory1 = new Factory("Iran Khodro", P);

Factory factory2 = factory1.DeepCopy();

factory2.Name = "Sapco";
factory2.Manager.Age = 50;

factory2.ShowInfo();
factory1.ShowInfo();

//foreach (Person person in people1)
//{
//    person.ShowInfo();
//}
