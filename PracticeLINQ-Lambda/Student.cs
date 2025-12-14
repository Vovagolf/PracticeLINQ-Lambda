using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeLINQ_Lambda
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public double AverageGrade { get; set; }
        public string Group { get; set; }

        public Student(int id, string firstName, string lastName, int age, double averageGrade, string group)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            AverageGrade = averageGrade;
            Group = group;
        }

        public override string ToString()
        {
            return $"Студент [Id: {Id}, Ім'я: {FirstName} {LastName}, Вік: {Age}, Середній бал: {AverageGrade:F2}, Група: {Group}]";
        }
    }
}