namespace LiqnApplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<University> universities = new List<University>()
            {
                new(1, "Harvard"),
                new(2, "Stanford"),
                new(3, "MIT")
            };

            List<Student> students = new List<Student>()
            {
                new Student(1, "Alice", Gender.Female, 21),
                new Student(2, "Bob", Gender.Male, 22),
                new Student(3, "Charlie", Gender.Male, 31),
                new Student(4, "David", Gender.Male, 43),
                new Student(5, "Eve", Gender.Female, 22)
            };




            ManageUniversity manageUniversity = new();

            foreach (var university in universities)
            {
                manageUniversity.AddUniversity(university);
            }

            Console.WriteLine();

            foreach (var student in students)
            {
                manageUniversity.AddStudent(student);
            }


            Console.WriteLine();

            Student.FindOldestStudent(students);

            Console.WriteLine();

            Student.FindMaleStudents(students);


            Console.ReadKey();
        }
    }
}

