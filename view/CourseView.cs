using StudentScoreSystem.pojo;
using StudentScoreSystem.service;
using StudentScoreSystem.service.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.view
{
    internal class CourseView
    {
        static IStudentService studentService = new StudentServiceImpl();
        static IScoreService scoreService = new ScoreServiceImpl();
        static ICourseService courseService = new CourseServiceImpl();

        public static void courseManagement()
        {
            Console.WriteLine("【课程管理】");
            Console.WriteLine("------------------------------------------------------------------------------");
            Console.WriteLine("     1.课程列表              2.添加课程");
            Console.WriteLine("     3.修改课程              4.删除课程");
            Console.WriteLine("     5.课程成绩排名");
            Console.WriteLine("     0.返回上级");
            Console.WriteLine("------------------------------------------------------------------------------");
        }

        public static void ShowCourse()
        {
            Console.WriteLine("【课程列表】");
            Console.WriteLine("------------------------------------------------------------------------------");
            Console.WriteLine("请选择排序方式：1 课程号   2 课程名   3 必修优先");
            Console.Write("请选择：");

            string option = (Console.ReadLine() ?? "").Trim();
            List<Course> courses = courseService.GetCourses();
            List<Course> lists;

            switch (option)
            {
                case "1":
                    lists = courses.OrderBy(c => c.Id).ToList();
                    break;
                case "2":
                    lists = courses.OrderBy(c => c.Name).ToList();
                    break;
                case "3":
                    // 必修在前（true 排前面），同性质再按课程号
                    lists = courses.OrderByDescending(c => c.IsRequired)
                                   .ThenBy(c => c.Id)
                                   .ToList();
                    break;
                default:
                    Console.WriteLine("排序方式无效，请输入 1 / 2 / 3");
                    return;
            }

            Console.WriteLine("------------------------------------------------------------------------------");
            Console.WriteLine("课程号\t课程名称\t性质");

            foreach (Course c in lists)
            {
                Console.WriteLine(c);
            }

            Console.WriteLine("------------------------------------------------------------------------------");
        }

        public static void ShowCourseAdd() {
            List<Course> courses = courseService.GetCourses();
            Console.WriteLine("【添加课程】");
            Console.WriteLine("------------------------------------------------------------------------------");

            string suggestId = NextCourseId(courses);
            Console.Write("课程号（直接回车使用建议值 " + suggestId + "）：");
            string id = (Console.ReadLine() ?? "").Trim();
            if (id.Length == 0)
            {
                id = suggestId;
            }

            if (courses.Any(c => c.Id == id))
            {
                Console.WriteLine("课程号 " + id + " 已存在，本次未添加");
                return;
            }

            Console.Write("课程名：");
            String name = (Console.ReadLine() ?? "").Trim();

            Console.Write("是否必修？(y/N)：");
            bool isRequired = (Console.ReadLine() ?? "").Trim().Equals("y", StringComparison.OrdinalIgnoreCase);

            try
            {
                Course course = new Course(id, name, isRequired);
                courses.Add(course);
                courseService.AddCourses(courses);
                Console.WriteLine("已添加课程 " + name + "（课程号 " + id + "，" + course.RequiredText + "）");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("添加失败：" + ex.Message);
            }
        }

        private static string NextCourseId(List<Course> courses)
        {
            // 从 C001 这类编号里取最大值 +1；没有可解析的就从 C001 开始
            long max = 0;
            foreach (Course c in courses)
            {
                if (c.Id.Length > 1
                    && (c.Id[0] == 'C' || c.Id[0] == 'c')
                    && long.TryParse(c.Id.AsSpan(1), out long n)
                    && n > max)
                {
                    max = n;
                }
            }

            return "C" + (max + 1).ToString("D3");
        }
    }
}
