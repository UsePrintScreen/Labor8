namespace TrpoLab
{
    // Преподаватель: человек + должность. За курсом закреплён ровно один преподаватель
    class Teacher : Person
    {
        public string Position { get; set; }     // должность

        public Teacher() : base()
        {
            Position = "";
        }

        public Teacher(string lastName, string firstName, string middleName, string position)
            : base(lastName, firstName, middleName)
        {
            Position = position;
        }
    }
}
