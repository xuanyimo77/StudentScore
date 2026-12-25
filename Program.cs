using StudentScoreSystem.dao;
using StudentScoreSystem.dao.Impl;
using StudentScoreSystem.pojo;
using StudentScoreSystem.service;
using StudentScoreSystem.service.Impl;
using StudentScoreSystem.utill;
using System.Reflection;

namespace StudentScoreSystem
{
    internal class Program
    {
         
        static void Main(string[] args)
        {
            IStudentService student = new StudentServiceImpl();
            Student student1 = new Student();
            //initData();
            //student.UpdateStudent("20230003","name","李慕婉");
            student.FindStudentByName("张三",out student1);
            Console.WriteLine(student1);

        }

        //static void initData() {

        //    List<Student> Students = new List<Student>();
        //    Students.Add(new Student("20230001", "张三", true, 19, "计科2301", 2023));
        //    Students.Add(new Student("20230002", "李四", true, 20, "计科2301", 2023));
        //    Students.Add(new Student("20230003", "王五", false, 19, "计科2301", 2023));
        //    Students.Add(new Student("20230004", "赵六", false, 20, "计科2302", 2023));
        //    Students.Add(new Student("20230005", "钱七", true, 21, "计科2302", 2023));
        //    Students.Add(new Student("20230006", "孙八", false, 19, "软工2301", 2023));
        //    StudentDaoImpl.AddStudents(Students);
        //    List<Student> s = StudentDaoImpl.GetStudents();
        //    s.ForEach(x => { Console.WriteLine(x); });

        //    List<Course> Courses = new List<Course>();
        //    Courses.Add(new Course("C001", "程序设计基础", true));
        //    Courses.Add(new Course("C002", "数据结构", true));
        //    Courses.Add(new Course("C003", "计算机网络", true));
        //    Courses.Add(new Course("C004", "数据库原理", true));
        //    Courses.Add(new Course("C005", "人工智能导论", false));
        //    CourseDao.AddCourses(Courses);
        //    List<Course> c = CourseDao.GetCourses();
        //    c.ForEach(course =>
        //    {
        //        Console.WriteLine(course);
        //    });

        //    List<Score> Scores = new List<Score>();
        //    DateTime d = new DateTime(2024, 1, 10);
        //    Scores.Add(new Score("20230001", "C001", 92, d));
        //    Scores.Add(new Score("20230001", "C002", 88, d));
        //    Scores.Add(new Score("20230001", "C003", 76, d));
        //    Scores.Add(new Score("20230001", "C004", 95, d));
        //    Scores.Add(new Score("20230001", "C005", 84, d));

        //    Scores.Add(new Score("20230002", "C001", 78, d));
        //    Scores.Add(new Score("20230002", "C002", 65, d));
        //    Scores.Add(new Score("20230002", "C003", 58, d));      // 不及格，用来演示"补考"筛选
        //    Scores.Add(new Score("20230002", "C004", 72, d));
        //    Scores.Add(new Score("20230002", "C005", 69, d));

        //    Scores.Add(new Score("20230003", "C001", 88, d));
        //    Scores.Add(new Score("20230003", "C002", 91, d));
        //    Scores.Add(new Score("20230003", "C003", 84, d));
        //    Scores.Add(new Score("20230003", "C004", 79, d));

        //    Scores.Add(new Score("20230004", "C001", 62, d));
        //    Scores.Add(new Score("20230004", "C002", 55, d));      // 不及格
        //    Scores.Add(new Score("20230004", "C003", 71, d));
        //    Scores.Add(new Score("20230004", "C005", 90, d));

        //    Scores.Add(new Score("20230005", "C001", 96, d));
        //    Scores.Add(new Score("20230005", "C002", 89, d));
        //    Scores.Add(new Score("20230005", "C003", 93, d));
        //    Scores.Add(new Score("20230005", "C004", 87, d));

        //    Scores.Add(new Score("20230006", "C001", 74, d));
        //    Scores.Add(new Score("20230006", "C003", 82, d));
        //    Scores.Add(new Score("20230006", "C004", 66, d));
        //    ScoreDao.AddStudents(Scores);
        //    List<Score> scores = ScoreDao.GetScores();
        //    scores.ForEach(s=> Console.WriteLine(s));
        //}
    }
}
