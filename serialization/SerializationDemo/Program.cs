using StudentManagement;
using System.Text.Json;

class Program
{
    static void Main()
    {
        // Create Object
        Student s1 = new Student
        {
            Id = 1,
            Name = "Sanika"
        };

        // Serialization
        string json = JsonSerializer.Serialize(s1);
        File.WriteAllText("Student.json", json);

        Console.WriteLine("Serialization:");
        Console.WriteLine(json);
    }
}