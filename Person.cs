namespace TrpoLab
{
    // Базовый класс «Человек»: общие данные для преподавателя и студента
    class Person
    {
        public string LastName { get; set; }     // фамилия
        public string FirstName { get; set; }    // имя
        public string MiddleName { get; set; }   // отчество

        public Person()
        {
            LastName = "";
            FirstName = "";
            MiddleName = "";
        }

        public Person(string lastName, string firstName, string middleName)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
        }

        // Полное ФИО одной строкой
        public string FullName
        {
            get { return LastName + " " + FirstName + " " + MiddleName; }
        }
    }
}
