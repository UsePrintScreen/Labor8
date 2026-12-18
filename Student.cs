namespace TrpoLab
{
    // Студент: человек + курс обучения, номер зачётной книжки и группа
    class Student : Person
    {
        public ushort Year { get; set; }               // курс обучения
        public ulong GradebookNumber { get; set; }     // номер зачётной книжки
        public string Group { get; set; }              // группа

        public Student() : base()
        {
            Group = "";
        }
    }
}
