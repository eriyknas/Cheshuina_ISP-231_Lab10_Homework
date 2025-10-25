//using System.Collections.Generic;
//using static Universitet;

//namespace Cheshuina_ISP_231_Lab10_Homework
//{
//    internal class Program
//    {
        
//        static void Main(string[] args)
//        {
            //var student = new { Name = "Настя", Age = 18, Group = "ИСП-231"};
            //Console.WriteLine($"Имя: {student.Name}, Возраст: {student.Age}, Группа: {student.Group}");
            //var students = new[]
            //{
            //    new {Name = "Алина", Age = 18, Group = "ИСП-231"},
            //    new {Name = "Вика", Age = 19, Group = "ИСП-233"},
            //    new {Name = "Марина", Age = 17, Group = "ИСП-232"},
            //    new {Name = "Артем", Age = 18, Group = "ИСП-233"},
            //    new {Name = "Костя", Age = 18, Group = "ИСП-231"},
            //};
            //Console.WriteLine("\nСписок студентов:");
            //Console.WriteLine("Имя\tВозраст\tГруппа");
            //foreach (var i in students)
            //{
            //    Console.WriteLine($"{i.Name}\t{i.Age}\t{i.Group}");
            //}


            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };
            //List<int> num = numbers.FindAll(n => n % 2 == 0);
            //Console.WriteLine("Четные числа: " + string.Join(", ",num));
            //List<int> multOf3 = numbers.FindAll(n => n % 3 == 0);
            //Console.WriteLine("Числа кратные 3: " + string.Join(", ",multOf3));


            //List<IPrintable> printables = new List<IPrintable>
            //{
            //    new Book { Title = "Война и мир"},
            //    new Magazine { Name = "Наука и жизнь"}
            //};
            //foreach (var i in printables)
            //{
            //    i.PrintInfo();
            //}


            //string[] cities = { "Волгоград", "Курск", "Москва", "Орел", "Краснодар", "Калининград" };
            //var startK = cities.Where(c => c.StartsWith("К"));
            //Console.WriteLine("Города на 'К': " + string.Join(", ",startK));
            //var sortedLen = cities.OrderBy(c => c.Length);
            //Console.WriteLine("Города по длине: " + string.Join(", ", sortedLen));
            //var longName = cities.Where(c => c.Length > 6);
            //Console.WriteLine("Города с длиной более 6: " + string.Join(", ", longName));
            
            
            //List<IPerson> people = new()
            //{
            //    new Student { Name = "Алексей", Age = 19, Group = "ИСП-231" },
            //    new Student { Name = "Мария", Age = 21, Group = "ИСП-232" },
            //    new Teacher { Name = "Лариса Васильевна", Age = 45, Department = "Информатика" },
            //    new Teacher { Name = "Сергей Петрович", Age = 50, Department = "Математика" }
            //};
            //var students = people.OfType<Student>().Where(s => s.Age > 20);
            //var teachers = people.OfType<Teacher>().Where(t => t.Department == "Математика");
            //var sorted = people.OrderBy(p => p.Name).ToList();
            //foreach (var person in sorted)
            //{
            //    Console.WriteLine(person.GetDescription());
            //}
//        }
//    }
//}
