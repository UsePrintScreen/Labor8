using System.Collections.Generic;

namespace TrpoLab
{
    // Курс факультатива: название, один преподаватель и список записавшихся студентов
    class Course
    {
        private readonly List<Student> students = new List<Student>();

        public string Title { get; private set; }
        public Teacher Teacher { get; private set; }

        public Course(string title, Teacher teacher)
        {
            Title = title;
            Teacher = teacher;
        }

        // Список записанных студентов (только для чтения)
        public IReadOnlyList<Student> Students
        {
            get { return students; }
        }

        // Запись студента на курс. false - если студент уже записан
        public bool Enroll(Student student)
        {
            if (students.Contains(student))
            {
                return false;
            }
            students.Add(student);
            return true;
        }
    }
}
