using System;
using System.Collections.Generic;

namespace TrpoLab
{
    // Система «Факультатив»: хранит курсы, студентов и оценки и реализует бизнес-логику.
    // Именно здесь классы взаимодействуют друг с другом (объекты передаются в методы).
    class Faculty
    {
        private readonly List<Course> courses = new List<Course>();
        private readonly List<Student> students = new List<Student>();
        private readonly List<Grade> grades = new List<Grade>();

        public string Name { get; private set; }

        public Faculty(string name)
        {
            Name = name;
        }

        public int CourseCount { get { return courses.Count; } }
        public int StudentCount { get { return students.Count; } }

        // Есть ли хотя бы один курс, на который записан студент
        public bool HasEnrolledStudents()
        {
            foreach (Course course in courses)
            {
                if (course.Students.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        public void AddCourse(Course course) { courses.Add(course); }
        public void AddStudent(Student student) { students.Add(student); }

        // Нумерация для пользователя начинается с 1
        public Course GetCourse(int number) { return courses[number - 1]; }
        public Student GetStudent(int number) { return students[number - 1]; }

        // Запись студента на курс
        public bool Enroll(Student student, Course course)
        {
            return course.Enroll(student);
        }

        // Выставление оценки: если студент уже имеет оценку по курсу - обновляем её
        public void SetGrade(Course course, Student student, byte mark, string review, string date)
        {
            Grade grade = FindGrade(course, student);
            if (grade == null)
            {
                grade = new Grade(student, course);
                grades.Add(grade);
            }
            grade.Mark = mark;
            grade.Review = review;
            grade.DateOfIssue = date;
        }

        private Grade FindGrade(Course course, Student student)
        {
            foreach (Grade grade in grades)
            {
                if (grade.Course == course && grade.Student == student)
                {
                    return grade;
                }
            }
            return null;
        }

        // Вывод списка студентов
        public void PrintStudents()
        {
            int index = 1;
            foreach (Student s in students)
            {
                Console.WriteLine("{0}. {1}, группа {2}, {3} курс, зачётка № {4}",
                    index, s.FullName, s.Group, s.Year, s.GradebookNumber);
                index++;
            }
        }

        // Вывод списка курсов с преподавателями и записанными студентами
        public void PrintCourses()
        {
            int index = 1;
            foreach (Course c in courses)
            {
                Console.WriteLine("{0}. {1}", index, c.Title);
                Console.WriteLine("   Преподаватель: {0} ({1})", c.Teacher.FullName, c.Teacher.Position);
                if (c.Students.Count == 0)
                {
                    Console.WriteLine("   Записанных студентов нет");
                }
                else
                {
                    Console.WriteLine("   Записаны:");
                    foreach (Student s in c.Students)
                    {
                        Console.WriteLine("     - {0} ({1})", s.FullName, s.Group);
                    }
                }
                index++;
            }
        }

        // Вывод итоговой ведомости по всем курсам
        public void PrintGrades()
        {
            Console.WriteLine("Ведомость: {0}", Name);
            Console.WriteLine("==========================================");
            foreach (Course c in courses)
            {
                Console.WriteLine("\r\nКурс: {0} (преподаватель {1})", c.Title, c.Teacher.FullName);
                int number = 1;
                foreach (Grade g in grades)
                {
                    if (g.Course != c)
                    {
                        continue;
                    }
                    Console.WriteLine("  {0}. {1}, гр. {2} | оценка: {3} | {4} | отзыв: {5}",
                        number, g.Student.FullName, g.Student.Group, g.Mark, g.DateOfIssue, g.Review);
                    number++;
                }
                if (number == 1)
                {
                    Console.WriteLine("  Оценок пока нет");
                }
            }
            Console.WriteLine("==========================================");
        }
    }
}
