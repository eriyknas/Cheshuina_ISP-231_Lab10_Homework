//internal class Universitet
//{
//    public interface IPerson
//    {
//        string Name { get; set; }
//        string GetDescription();
//    }
//    public class Student : IPerson
//    {
//        public string Name { get; set; }
//        public int Age { get; set; }
//        public string Group {  get; set; }
//        public string GetDescription() => $"Студент: {Name}, {Age} лет, группа {Group}";
//    }
//    public class Teacher : IPerson
//    {
//        public string Name { get; set; }
//        public int Age { get; set; }
//        public string Department { get; set; }
//        public string GetDescription() => $"Преподаватель: {Name}, {Age} лет, кафедра {Department}";
//    }
//    static async Task<List<Student>> LoadStudentsAsync()
//    {
//        await Task.Delay(3000);
//        return new List<Student>
//    {
//        new Student { Name = "Иван", Age = 20, Group = "ИСП-21" },
//        new Student { Name = "Елена", Age = 22, Group = "ИСП-23" }
//    };
//    }
//}
