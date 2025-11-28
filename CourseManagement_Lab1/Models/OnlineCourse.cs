public class OnlineCourse : Course
{
    public string Platform { get; set; } = string.Empty;

    public OnlineCourse(string name, string description, string platform)
        : base(name, description)
    {
        Platform = platform;
    }

    public override void DisplayCourseInfo()
    {
        base.DisplayCourseInfo();
        Console.WriteLine($"Тип: Онлайн-курс");
        Console.WriteLine($"Платформа: {Platform}");
    }

    public void StartVideoConference()
    {
        Console.WriteLine($"Видеоконференция запущена на платформе {Platform}");
    }
}