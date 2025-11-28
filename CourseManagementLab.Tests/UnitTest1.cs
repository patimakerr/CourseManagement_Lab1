using Xunit;

namespace CourseManagementLab.Tests
{
    public class CourseTests
    {
        [Fact]
        public void TestCourseCreation()
        {

            Course course = new Course("Тестовый курс", "Описание");


            Assert.Equal("Тестовый курс", course.Name);
            Assert.Equal("Описание", course.Description);
        }

        [Fact]
        public void TestOnlineCourseInheritance()
        {

            OnlineCourse onlineCourse = new OnlineCourse("C#", "Программирование", "Zoom");


            Assert.IsAssignableFrom<Course>(onlineCourse);
            Assert.Equal("Zoom", onlineCourse.Platform);
        }

        [Fact]
        public void TestTeacherAssignment()
        {
            Course course = new Course("Тест", "Описание");
            Teacher teacher = new Teacher("Иван", "ivan@test.ru", "IT");

            course.AssignTeacher(teacher);

            Assert.Equal(teacher, course.Teacher);
            Assert.Equal("Иван", course.Teacher!.Name);  
        }

        [Fact]
        public void TestStudentEnrollment()
        {
            Course course = new Course("Тест", "Описание");
            Student student = new Student("Алексей", "alex@test.ru", "S001");

            course.EnrollStudent(student);

            course.DisplayEnrolledStudents(); 
        }

        [Fact]
        public void TestPolymorphism()
        {
            Course online = new OnlineCourse("Онлайн", "Курс", "Платформа");
            Course offline = new OfflineCourse("Офлайн", "Курс", "Аудитория");

            Assert.IsType<OnlineCourse>(online);
            Assert.IsType<OfflineCourse>(offline);
            Assert.IsAssignableFrom<Course>(online);
            Assert.IsAssignableFrom<Course>(offline);
        }
    }
}