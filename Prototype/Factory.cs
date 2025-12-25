using System.Text.Json;

namespace JsonPrototype
{
    [System.Serializable]

    public class Factory : Object, IPrototype<Factory>
    {
        public string Name { get; set; }
        public Person Manager { get; set; }
        public Factory(string name, Person manager)
        {
            Name = name;
            Manager = manager;
        }
        public Factory Clone()
        {
            return ((Factory)MemberwiseClone());
        }
        public Factory DeepCopy()
        {
            var jsonOption = new JsonSerializerOptions();
            string json = JsonSerializer.Serialize(this, jsonOption);
            var factory = JsonSerializer.Deserialize<Factory>(json, jsonOption);
            return (factory);
        }
        public void ShowInfo()
        {
            Console.WriteLine("Factory Name: " + Name);

            if (Manager != null)
                Manager.ShowInfo();
        }
    }
}
