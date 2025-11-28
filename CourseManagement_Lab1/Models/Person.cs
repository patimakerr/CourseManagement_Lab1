public class Person
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public Person(string name, string email)
    {
        Name = name;
        Email = email;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Имя: {Name}, Email: {Email}");
    }
}