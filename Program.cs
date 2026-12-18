using System;
using System.Text;

namespace TrpoLab
{
    class Program
    {
        static void Main(string[] args)
        {
            // Чтобы русские буквы корректно вводились и выводились в консоли
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Faculty faculty = new Faculty("Факультатив");
            byte selectItem = 0;       // выбранный пункт меню
            bool correctInput = false; // результат проверки ввода
            string tmpStr = "";

            while (selectItem != 7)
            {
                ClearScreen();
                Console.WriteLine("Система «Факультатив»\r\n");

                switch (selectItem)
                {
                    // ---------- главное меню ----------
                    case 0:
                        Console.WriteLine("Выберите действие:");
                        Console.WriteLine("1 - Добавить курс (с преподавателем)");
                        Console.WriteLine("2 - Добавить студента");
                        Console.WriteLine("3 - Записать студента на курс");
                        Console.WriteLine("4 - Выставить оценку и отзыв");
                        Console.WriteLine("5 - Показать курсы");
                        Console.WriteLine("6 - Показать ведомость");
                        Console.WriteLine("7 - Выход");
                        Console.Write("> ");
                        tmpStr = Console.ReadLine();
                        correctInput = byte.TryParse(tmpStr, out selectItem);
                        if (selectItem > 7 || !correctInput)
                        {
                            Console.WriteLine("Ошибка ввода!");
                            Pause();
                            selectItem = 0;
                        }
                        break;

                    // ---------- 1. добавить курс ----------
                    case 1:
                        Teacher teacher = new Teacher();
                        string title = ReadText("Введите название курса: ");
                        teacher.LastName = ReadText("Введите фамилию преподавателя: ");
                        teacher.FirstName = ReadText("Введите имя преподавателя: ");
                        teacher.MiddleName = ReadText("Введите отчество преподавателя: ");
                        teacher.Position = ReadText("Введите должность преподавателя: ");
                        faculty.AddCourse(new Course(title, teacher));
                        Console.WriteLine("\r\nКурс добавлен!");
                        Pause();
                        selectItem = 0;
                        break;

                    // ---------- 2. добавить студента ----------
                    case 2:
                        Student student = new Student();
                        student.LastName = ReadText("Введите фамилию студента: ");
                        student.FirstName = ReadText("Введите имя студента: ");
                        student.MiddleName = ReadText("Введите отчество студента: ");
                        student.Year = (ushort)ReadNumber("Введите курс студента (1-6): ", 1, 6);
                        student.GradebookNumber = ReadUlong("Введите номер зачётной книжки: ");
                        student.Group = ReadText("Введите группу студента: ");
                        faculty.AddStudent(student);
                        Console.WriteLine("\r\nСтудент добавлен!");
                        Pause();
                        selectItem = 0;
                        break;

                    // ---------- 3. записать студента на курс ----------
                    case 3:
                        if (faculty.CourseCount == 0 || faculty.StudentCount == 0)
                        {
                            Console.WriteLine("Сначала добавьте хотя бы один курс и одного студента!");
                        }
                        else
                        {
                            faculty.PrintStudents();
                            int studentNum = ReadNumber("\r\nНомер студента: ", 1, faculty.StudentCount);
                            Console.WriteLine();
                            faculty.PrintCourses();
                            int courseNum = ReadNumber("\r\nНомер курса: ", 1, faculty.CourseCount);

                            bool enrolled = faculty.Enroll(faculty.GetStudent(studentNum), faculty.GetCourse(courseNum));
                            if (enrolled)
                            {
                                Console.WriteLine("\r\nСтудент записан на курс!");
                            }
                            else
                            {
                                Console.WriteLine("\r\nСтудент уже записан на этот курс!");
                            }
                        }
                        Pause();
                        selectItem = 0;
                        break;

                    // ---------- 4. выставить оценку ----------
                    case 4:
                        if (!faculty.HasEnrolledStudents())
                        {
                            Console.WriteLine("Нет курсов с записанными студентами!");
                        }
                        else
                        {
                            faculty.PrintCourses();
                            Course course = faculty.GetCourse(ReadNumber("\r\nНомер курса: ", 1, faculty.CourseCount));
                            if (course.Students.Count == 0)
                            {
                                Console.WriteLine("На этот курс никто не записан!");
                            }
                            else
                            {
                                Console.WriteLine("Студенты курса:");
                                for (int i = 0; i < course.Students.Count; i++)
                                {
                                    Console.WriteLine("{0}. {1}", i + 1, course.Students[i].FullName);
                                }
                                Student chosen = course.Students[ReadNumber("\r\nНомер студента: ", 1, course.Students.Count) - 1];
                                byte mark = (byte)ReadNumber("Введите оценку (0-10): ", 0, 10);
                                string review = ReadText("Введите отзыв: ");
                                Console.Write("Введите дату (Ввод - сегодняшняя): ");
                                string date = Console.ReadLine();
                                if (string.IsNullOrWhiteSpace(date))
                                {
                                    date = DateTime.Now.ToString("dd.MM.yyyy");
                                }
                                faculty.SetGrade(course, chosen, mark, review, date);
                                Console.WriteLine("\r\nОценка внесена!");
                            }
                        }
                        Pause();
                        selectItem = 0;
                        break;

                    // ---------- 5. показать курсы ----------
                    case 5:
                        if (faculty.CourseCount == 0)
                        {
                            Console.WriteLine("Курсов пока нет!");
                        }
                        else
                        {
                            faculty.PrintCourses();
                        }
                        Pause();
                        selectItem = 0;
                        break;

                    // ---------- 6. показать ведомость ----------
                    case 6:
                        if (faculty.CourseCount == 0)
                        {
                            Console.WriteLine("Курсов пока нет!");
                        }
                        else
                        {
                            faculty.PrintGrades();
                        }
                        Pause();
                        selectItem = 0;
                        break;

                    default:
                        selectItem = 0;
                        break;
                }
            }

            Console.WriteLine("Работа программы завершена.");
        }

        // ---------- вспомогательные методы ввода с проверкой ----------

        // Читает непустую строку
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = ReadLineOrExit();
                if (!string.IsNullOrWhiteSpace(s))
                {
                    return s.Trim();
                }
                Console.WriteLine("Ошибка ввода! Строка не должна быть пустой. Повторите ввод");
            }
        }

        // Читает целое число из диапазона [min, max]
        static int ReadNumber(string prompt, int min, int max)
        {
            int value;
            while (true)
            {
                Console.Write(prompt);
                bool ok = int.TryParse(ReadLineOrExit(), out value);
                if (ok && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine("Ошибка ввода! Введите число от {0} до {1}", min, max);
            }
        }

        // Читает беззнаковое целое (номер зачётной книжки)
        static ulong ReadUlong(string prompt)
        {
            ulong value;
            while (true)
            {
                Console.Write(prompt);
                if (ulong.TryParse(ReadLineOrExit(), out value))
                {
                    return value;
                }
                Console.WriteLine("Ошибка ввода! Повторите ввод");
            }
        }

        // ReadLine, который не зацикливается, если ввод закончился (Ctrl+Z / Ctrl+D)
        static string ReadLineOrExit()
        {
            string s = Console.ReadLine();
            if (s == null)
            {
                Environment.Exit(0);
            }
            return s;
        }

        static void Pause()
        {
            Console.Write("\r\nНажмите \"Ввод\" для продолжения");
            ReadLineOrExit();
        }

        static void ClearScreen()
        {
            try { Console.Clear(); }
            catch (System.IO.IOException) { /* вывод перенаправлен - очищать нечего */ }
        }
    }
}
