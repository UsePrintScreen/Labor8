namespace TrpoLab
{
    // Оценка: кто (Student), по какому курсу (Course), сама оценка, отзыв и дата
    class Grade
    {
        public Student Student { get; private set; }
        public Course Course { get; private set; }
        public byte Mark { get; set; }              // оценка (0-10)
        public string Review { get; set; }          // отзыв преподавателя
        public string DateOfIssue { get; set; }     // дата выставления

        public Grade(Student student, Course course)
        {
            Student = student;
            Course = course;
            Review = "";
            DateOfIssue = "";
        }
    }
}
