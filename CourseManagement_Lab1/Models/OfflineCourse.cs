public class OfflineCourse : Course
{
    public string Classroom { get; set; } = string.Empty;

    public OfflineCourse(string name, string description, string classroom)
        : base(name, description)
    {
        Classroom = classroom;
    }

    public override void DisplayCourseInfo()
    {
        base.DisplayCourseInfo();
        Console.WriteLine($"Тип: Офлайн-курс");
        Console.WriteLine($"Аудитория: {Classroom}");
    }

    public void ReserveClassroom()
    {
        Console.WriteLine($"Аудитория {Classroom} зарезервирована для курса {Name}");
    }
}