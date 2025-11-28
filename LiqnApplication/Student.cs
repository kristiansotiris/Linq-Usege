namespace LiqnApplication
{
    internal class Student(int id, string name, Gender gender, int age)
    {
        public int Id { get; set; } = id;
        public string Name { get; set; } = name;
        public Gender Gender { get; set; } = gender;
        public int Age { get; set; } = age;
        public int UniversityId { get; set; }

        public static void FindMaleStudents(List<Student> students)
        {
            int totalmale = 0;
            var query = from student in students
                        where student.Gender == Gender.Male
                        select student;

            foreach (var item in query)
            {

                totalmale++;

                Console.WriteLine($"Student: {item.Name} Gender: {item.Gender}");
            }
            Console.WriteLine($"Total male students: {totalmale}");
        }

        public static void FindOldestStudent(List<Student> students)
        {
            var query = from student in students
                        orderby student.Age descending
                        select student;

            var oldest = query.FirstOrDefault();

            if (oldest != null)
            {
                Console.WriteLine($"Oldest student: {oldest.Name}, Age: {oldest.Age}");

            }

        }
        public override string ToString()
        {
            return $"Student Id: {Id}, Name: {Name}, Gender: {Gender}, Age: {Age}, University Id: {UniversityId}";
        }
    }
}
