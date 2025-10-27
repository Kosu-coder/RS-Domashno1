using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Десито_домашно
{
    internal class Students
    {
        private string name;
        private int age;
        private double grade;

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 3)
                {
                    throw new ArgumentException("Name cannot be smaller thant 3 letters.");
                }
                name = value;
            }
        }
        public int Age
        {
            get { return age; }
            set
            {
                if (value < 6 || value > 20)
                {
                    {
                        throw new ArgumentOutOfRangeException("Age must be between 6 and 20.");
                    }

                }
                age = value;
            }
        }

        public double Grade
        {
            get { return grade; }
            set
            {
                if (value < 2.00 || value > 6.00)
                {
                    throw new ArgumentException("Grade must be between 2 and 6");
                }
                grade = value;
            }

        }

        public Students(string Name, int Age, double Grade)
        {
            this.Name = Name;
            this.Age = Age;
            this.Grade = Grade;
        }

    }
}
