public class CourseManager
{
    private List<Course> courses = new List<Course>();
    private List<Teacher> teachers = new List<Teacher>();
    private List<Student> students = new List<Student>();

    public void AddTeacher(Teacher teacher)
    {
        teachers.Add(teacher);
        Console.WriteLine($"Добавлен преподаватель: {teacher.Name}");
    }

    public void AddStudent(Student student)
    {
        students.Add(student);
        Console.WriteLine($"Добавлен студент: {student.Name}");
    }

    public void AddCourse(Course course)
    {
        courses.Add(course);
        Console.WriteLine($"Добавлен курс: {course.Name}");
    }

    public void AssignTeacherToCourse(string courseName, string teacherName)
    {
        var course = courses.Find(c => c.Name == courseName);
        var teacher = teachers.Find(t => t.Name == teacherName);

        if (course != null && teacher != null)
        {
            course.AssignTeacher(teacher);
        }
        else
        {
            Console.WriteLine("Курс или преподаватель не найден");
        }
    }

    public void EnrollStudentInCourse(string courseName, string studentName)
    {
        var course = courses.Find(c => c.Name == courseName);
        var student = students.Find(s => s.Name == studentName);

        if (course != null && student != null)
        {
            course.EnrollStudent(student);
        }
        else
        {
            Console.WriteLine("Курс или студент не найден");
        }
    }

    public void DisplayCoursesByTeacher(string teacherName)
    {
        var teacherCourses = courses.Where(c => c.Teacher?.Name == teacherName).ToList();

        Console.WriteLine($"Курсы преподавателя {teacherName}:");
        foreach (var course in teacherCourses)
        {
            Console.WriteLine($"  - {course.Name}");
        }
    }

    public void DisplayAllInfo()
    {
        Console.WriteLine("\n ВСЯ ИНФОРМАЦИЯ ");

        Console.WriteLine("\nПреподаватели:");
        foreach (var teacher in teachers)
        {
            teacher.DisplayInfo();
        }

        Console.WriteLine("\nСтуденты:");
        foreach (var student in students)
        {
            student.DisplayInfo();
        }

        Console.WriteLine("\nКурсы:");
        foreach (var course in courses)
        {
            course.DisplayCourseInfo();
            Console.WriteLine();
        }
    }
}