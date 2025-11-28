public class Teacher : Person
{
    public string Department { get; set; } = string.Empty;

    public Teacher(string name, string email, string department)
        : base(name, email)
    {
        Department = department;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Преподаватель: {Name}, Кафедра: {Department}");
    }

    public void TeachCourse(string courseName)
    {
        Console.WriteLine($"{Name} преподает курс: {courseName}");
    }
}