using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Десито_домашно;

namespace studentoop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name;
            int age;
            double grade;

            Console.Write("Enter name: ");
            name = Console.ReadLine();

            Console.Write("Enter age: ");
            while (!int.TryParse(Console.ReadLine(), out age))
            {
                Console.WriteLine("Try again:");
            }

            Console.Write("Enter grade: ");
            while (!double.TryParse(Console.ReadLine(), out grade))
            {
                Console.WriteLine("Try again:");
            }

            try
            {
                Students s = new Students(name, age, grade);
                Console.WriteLine("The student is created");
                Console.WriteLine(s);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine($"\nStudent Information:");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Grade: {grade}");
        }
    }
}
