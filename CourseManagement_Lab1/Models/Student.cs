public class Student : Person
{
    public string StudentId { get; set; } = string.Empty;

    public Student(string name, string email, string studentId)
        : base(name, email)
    {
        StudentId = studentId;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Студент: {Name}, ID: {StudentId}");
    }

    public void StudyCourse(string courseName)
    {
        Console.WriteLine($"{Name} изучает курс: {courseName}");
    }
}