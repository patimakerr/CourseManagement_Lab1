public class Course
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Teacher? Teacher { get; set; } 
    private List<Student> students = new List<Student>();

    public Course(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public void AssignTeacher(Teacher teacher)
    {
        Teacher = teacher;
        Console.WriteLine($"Преподаватель {teacher.Name} назначен на курс {Name}");
    }

    public void EnrollStudent(Student student)
    {
        if (!students.Contains(student))
        {
            students.Add(student);
            Console.WriteLine($"Студент {student.Name} записан на курс {Name}");
        }
        else
        {
            Console.WriteLine($"Студент {student.Name} уже записан на этот курс");
        }
    }

    public void DisplayEnrolledStudents()
    {
        Console.WriteLine($"Студенты курса {Name}:");
        foreach (var student in students)
        {
            Console.WriteLine($"  - {student.Name}");
        }
    }

    public virtual void DisplayCourseInfo()
    {
        Console.WriteLine($"Курс: {Name}");
        Console.WriteLine($"Описание: {Description}");
        Console.WriteLine($"Преподаватель: {Teacher?.Name ?? "Не назначен"}");
        Console.WriteLine($"Количество студентов: {students.Count}");
    }
}