using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using deserialization;

class Program
{
    static void Main()
    {
        // Read JSON file
        string json = File.ReadAllText("student.json");

      // Deserialization
        List<Student> students =JsonSerializer.Deserialize<List<Student>>(json)?? new List<Student>();

        Console.WriteLine("Deserialization:");

        foreach (Student s in students)
        {
            Console.WriteLine("Student Name: " + s.Name);
            Console.WriteLine("Student Age: " + s.Age);
            Console.WriteLine();
        }
    }
}