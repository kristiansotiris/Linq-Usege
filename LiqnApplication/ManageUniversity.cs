using System;
using System.Collections.Generic;
using System.Text;

namespace LiqnApplication
{
    internal class ManageUniversity
    {
        public List<University> Universities { get; set; } = new List<University>();
        public List<Student> Students { get; set; } = new List<Student>();

        public void AddUniversity(University university)
        {
            Universities.Add(university);
            Console.WriteLine($"University added: {university.Name}");
        }

        public void AddStudent(Student student)
        {
            Students.Add(student);
            Console.WriteLine($"Student added: {student.Name}");
        }


    }
}
