using System;
using System.Collections.Generic;
using System.Linq;

namespace PracticeLINQ_Lambda
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("*-* Практика з лямбда-виразами та LINQ *-*\n");

            List<Student> students = new List<Student>
            {
                new Student(1, "Олександр", "Петренко", 20, 4.5, "КН-21"),
                new Student(2, "Марія", "Коваленко", 19, 4.8, "КН-22"),
                new Student(3, "Іван", "Іваненко", 21, 3.9, "КН-21"),
                new Student(4, "Олена", "Сидоренко", 20, 5.0, "КН-23"),
                new Student(5, "Дмитро", "Мельник", 22, 4.2, "КН-22"),
                new Student(6, "Анна", "Шевченко", 19, 4.7, "КН-23"),
                new Student(7, "Володимир", "Бондаренко", 21, 3.5, "КН-23"),
                new Student(8, "Наталія", "Ткаченко", 20, 4.9, "КН-22")
            };

            Console.WriteLine("Всі студенти:");
            foreach (var student in students)
            {
                Console.WriteLine($"  - {student}");
            }
            Console.WriteLine();

            Console.WriteLine("*** 1. WHERE - Фільтрація студентів ***");
            Console.WriteLine("Студенти з середнім балом >= 4.5:");
            var excellentStudents = students.Where(s => s.AverageGrade >= 4.5);
            foreach (var student in excellentStudents)
            {
                Console.WriteLine($"  - {student.FirstName} {student.LastName} (Бал: {student.AverageGrade:F2})");
            }
            Console.WriteLine();

            Console.WriteLine("Студенти з групи КН-23:");
            var groupKN21 = students.Where(s => s.Group == "КН-23");
            foreach (var student in groupKN21)
            {
                Console.WriteLine($"  - {student.FirstName} {student.LastName}");
            }
            Console.WriteLine();

            Console.WriteLine("Студенти віком більше 20 років:");
            var olderStudents = students.Where(s => s.Age > 20);
            foreach (var student in olderStudents)
            {
                Console.WriteLine($"  - {student.FirstName} {student.LastName} (Вік: {student.Age})");
            }
            Console.WriteLine();

            Console.WriteLine("** 2. ORDERBY - Сортування студентів **");
            Console.WriteLine("Студенти, відсортовані за середнім балом (від більшого до меншого):");
            var sortedByGrade = students.OrderByDescending(s => s.AverageGrade);
            foreach (var student in sortedByGrade)
            {
                Console.WriteLine($"  - {student.FirstName} {student.LastName} (Бал: {student.AverageGrade:F2})");
            }
            Console.WriteLine();

            Console.WriteLine("Студенти, відсортовані за віком (від меншого до більшого):");
            var sortedByAge = students.OrderBy(s => s.Age);
            foreach (var student in sortedByAge)
            {
                Console.WriteLine($"  - {student.FirstName} {student.LastName} (Вік: {student.Age})");
            }
            Console.WriteLine();

            Console.WriteLine("Студенти, відсортовані за прізвищем, потім за ім'ям:");
            var sortedByName = students.OrderBy(s => s.LastName).ThenBy(s => s.FirstName);
            foreach (var student in sortedByName)
            {
                Console.WriteLine($"  - {student.LastName} {student.FirstName}");
            }
            Console.WriteLine();

            Console.WriteLine("*** 3. SELECT - Проекція (перетворення даних) ***");
            Console.WriteLine("Тільки імена та прізвища студентів:");
            var fullNames = students.Select(s => $"{s.FirstName} {s.LastName}");
            foreach (var name in fullNames)
            {
                Console.WriteLine($"  - {name}");
            }
            Console.WriteLine();

            Console.WriteLine("Анонімні об'єкти з ім'ям та середнім балом:");
            var nameAndGrade = students.Select(s => new { s.FirstName, s.AverageGrade });
            foreach (var item in nameAndGrade)
            {
                Console.WriteLine($"  - {item.FirstName}: {item.AverageGrade:F2}");
            }
            Console.WriteLine();

            Console.WriteLine("Список груп студентів:");
            var groups = students.Select(s => s.Group).Distinct();
            foreach (var group in groups)
            {
                Console.WriteLine($"  - {group}");
            }
            Console.WriteLine();

            Console.WriteLine("** 4. КОМБІНАЦІЯ МЕТОДІВ **");
            Console.WriteLine("Студенти з групи КН-22, відсортовані за балом (від більшого до меншого):");
            var filteredAndSorted = students
                .Where(s => s.Group == "КН-22")
                .OrderByDescending(s => s.AverageGrade)
                .Select(s => $"{s.FirstName} {s.LastName} - {s.AverageGrade:F2}");
            foreach (var item in filteredAndSorted)
            {
                Console.WriteLine($"  - {item}");
            }
            Console.WriteLine();

            Console.WriteLine("*** 5. FIRST - Перший елемент ***");
            try
            {
                var firstExcellent = students.Where(s => s.AverageGrade >= 4.5).First();
                Console.WriteLine($"Перший студент з балом >= 4.5: {firstExcellent.FirstName} {firstExcellent.LastName}");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Не знайдено студентів з балом >= 4.5");
            }
            Console.WriteLine();

            Console.WriteLine("**6.FIRSTORDEFAULT - Перший елемент або null**");
            var firstFromGroup = students.FirstOrDefault(s => s.Group == "КН-25");
            if (firstFromGroup != null)
            {
                Console.WriteLine($"Перший студент з групи КН-25: {firstFromGroup.FirstName} {firstFromGroup.LastName}");
            }
            else
            {
                Console.WriteLine("Студентів з групи КН-25 не знайдено (повернуто null)");
            }
            Console.WriteLine();

            var firstWithHighGrade = students.FirstOrDefault(s => s.AverageGrade >= 4.8);
            if (firstWithHighGrade != null)
            {
                Console.WriteLine($"Перший студент з балом >= 4.8: {firstWithHighGrade.FirstName} {firstWithHighGrade.LastName} (Бал: {firstWithHighGrade.AverageGrade:F2})");
            }
            Console.WriteLine();
            Console.WriteLine($"Кількість студентів з балом >= 4.5: {students.Count(s => s.AverageGrade >= 4.5)}");
            Console.WriteLine($"Середній бал всіх студентів: {students.Average(s => s.AverageGrade):F2}");
            Console.WriteLine($"Найвищий бал: {students.Max(s => s.AverageGrade):F2}");
            Console.WriteLine($"Найнижчий бал: {students.Min(s => s.AverageGrade):F2}");
            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}