using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(" СИСТЕМА УПРАВЛЕНИЯ КУРСАМИ ");

        CourseManager manager = new CourseManager();

        Console.WriteLine("\n1. СОЗДАНИЕ ОБЪЕКТОВ:");

        Teacher teacher1 = new Teacher("Иван Петров", "ivan@university.ru", "Компьютерные науки");
        Teacher teacher2 = new Teacher("Мария Сидорова", "maria@university.ru", "Математика");
        manager.AddTeacher(teacher1);
        manager.AddTeacher(teacher2);

        Student student1 = new Student("Алексей Иванов", "alex@student.ru", "S001");
        Student student2 = new Student("Екатерина Смирнова", "ekaterina@student.ru", "S002");
        Student student3 = new Student("Дмитрий Алексеев", "dmitry@student.ru", "S003");
        manager.AddStudent(student1);
        manager.AddStudent(student2);
        manager.AddStudent(student3);

        Console.WriteLine("\n2. СОЗДАНИЕ КУРСОВ РАЗНЫХ ТИПОВ:");

        OnlineCourse onlineCourse = new OnlineCourse("C# Программирование", "Основы C# и .NET", "Zoom");
        OfflineCourse offlineCourse = new OfflineCourse("Базы данных", "SQL и проектирование БД", "Аудитория 301");

        manager.AddCourse(onlineCourse);
        manager.AddCourse(offlineCourse);

        Console.WriteLine("\n3. НАЗНАЧЕНИЕ ПРЕПОДАВАТЕЛЕЙ И ЗАПИСЬ СТУДЕНТОВ:");

        manager.AssignTeacherToCourse("C# Программирование", "Иван Петров");
        manager.AssignTeacherToCourse("Базы данных", "Мария Сидорова");

        manager.EnrollStudentInCourse("C# Программирование", "Алексей Иванов");
        manager.EnrollStudentInCourse("C# Программирование", "Екатерина Смирнова");
        manager.EnrollStudentInCourse("Базы данных", "Алексей Иванов");
        manager.EnrollStudentInCourse("Базы данных", "Дмитрий Алексеев");

        Console.WriteLine("\n4. РАБОТА С РАЗНЫМИ ПРОГРАММАМИ");

        Course[] allCourses = { onlineCourse, offlineCourse };

        foreach (Course course in allCourses)
        {
            course.DisplayCourseInfo();
            Console.WriteLine();
        }

        Console.WriteLine("\n5. СПЕЦИАЛЬНЫЕ ФУНКЦИИ:");

        onlineCourse.StartVideoConference();
        offlineCourse.ReserveClassroom();

        Console.WriteLine("\n6. КУРСЫ ПРЕПОДАВАТЕЛЯ:");
        manager.DisplayCoursesByTeacher("Иван Петров");

        Console.WriteLine("\n7. СПИСКИ СТУДЕНТОВ:");
        onlineCourse.DisplayEnrolledStudents();
        offlineCourse.DisplayEnrolledStudents();

        Console.WriteLine("\n ПРОГРАММА ЗАВЕРШЕНА ");
        Console.ReadKey();
    }
}