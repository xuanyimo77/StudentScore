using StudentScoreSystem.dao;
using StudentScoreSystem.dao.Impl;
using StudentScoreSystem.pojo;
using StudentScoreSystem.service;
using StudentScoreSystem.service.Impl;
using StudentScoreSystem.utill;
using StudentScoreSystem.view;
using System.Reflection;

namespace StudentScoreSystem
{
    internal class Program
    {
        static IStudentService studentService = new StudentServiceImpl();
        static ICourseService courseService = new CourseServiceImpl();
        IScoreService scoreService = new ScoreServiceImpl();
        static bool inputClosed = false;

        static void Main(string[] args)
        {
            while (!inputClosed)
            {
                Console.WriteLine();
                StudentView.showMain();
                Console.Write("请选择操作（0退出系统）：");

                string? input = Console.ReadLine();
                if (input == null)
                {
                    inputClosed = true;
                    break;
                }
                input = input.Trim();

                switch (input)
                {
                    case "":
                        // 直接回车：重新显示菜单
                        break;
                    case "0":
                        Console.WriteLine("已退出系统，再见！");
                        return;
                    case "1":
                        StudentMenuLoop();
                        break;
                    case "2":
                        CourseMenuLoop();
                        break;
                    case "3":
                        Console.WriteLine("【成绩管理】暂未实现");
                        break;
                    case "4":
                        Console.WriteLine("【统计报表】暂未实现");
                        break;
                    default:
                        Console.WriteLine("无效选项：" + input + "，请输入 0~4");
                        break;
                }
            }

            Console.WriteLine("输入已结束，程序退出");
        }

        // 学生管理子菜单循环：选 0 返回主菜单
        static void StudentMenuLoop()
        {
            while (!inputClosed)
            {
                Console.WriteLine();
                StudentView.studentManagement();
                Console.Write("请选择操作（0返回上级）：");

                string? option = Console.ReadLine();
                if (option == null)
                {
                    inputClosed = true;
                    return;
                }
                option = option.Trim();

                if (option == "0")
                {
                    return;      // 返回上级
                }

                if (option == "")
                {
                    continue;    // 直接回车：重画子菜单
                }

                StuManaOption(option);
            }
        }

        static void StuManaOption(string option) { 

            switch (option) { 
                case "1":
                    StudentView.ShowStudent();
                    Console.WriteLine("请输入排序规则（1学号 2姓名 3班级 4年龄 5入学年份）：");
                    string sortOption = Console.ReadLine();
                    List<Student> students = studentService.GetStudents();
                    List<Student> lists = StudentSort.StudentSort1(sortOption, students);

                    if (lists == null)
                    {
                        Console.WriteLine("排序规则无效，请输入 1-5");
                        break;
                    }
                    lists.ForEach(s => Console.WriteLine(s));
                    break;
                case "2":
                    StudentView.ShowStudentAdd();
                    break;
                case"3":
                    // 修改学生（改学号会同步成绩表，失败自动回滚）
                    StudentView.ShowStudentUpdate();
                    break;
                case"4":
                    // 删除学生（连同成绩一起删，失败自动回滚）
                    StudentView.ShowStudentDelete();
                    break;
                case"5":
                    // 查找学生：按学号 / 姓名 / 班级关键字
                    StudentView.ShowFindStudent();
                    break;
                case"6":
                    // 按学号查看该生课程成绩 + 条数/总分统计
                    StudentView.ShowStudentScore();
                    break;
                default:
                    Console.WriteLine("无效选项：" + option + "，请输入 0~6");
                    break;

            } 
        }


        // 课程管理子菜单循环：选 0 返回主菜单
        static void CourseMenuLoop()
        {
            while (!inputClosed)
            {
                Console.WriteLine();
                CourseView.courseManagement();
                Console.Write("请选择操作（0返回上级）：");

                string? option = Console.ReadLine();
                if (option == null)
                {
                    inputClosed = true;
                    return;
                }
                option = option.Trim();

                if (option == "0")
                {
                    return;      // 返回上级
                }

                if (option == "")
                {
                    continue;    // 直接回车：重画子菜单
                }

                CouManaOption(option);
            }
        }

        static void CouManaOption(string option)
        {
            switch (option)
            {
                case "1":
                    CourseView.ShowCourse();
                    string sortOption = Console.ReadLine();
                    List<Course> courses = courseService.GetCourses();
                    List<Course> lists = StudentSort.StudentSort1(sortOption, courses);

                    if (lists == null)
                    {
                        Console.WriteLine("排序规则无效，请输入 1-3");
                        break;
                    }
                    lists.ForEach(s => Console.WriteLine(s));
                    break;
                case "2":
                    Console.WriteLine("【添加课程】暂未实现");
                    break;
                case "3":
                    Console.WriteLine("【修改课程】暂未实现");
                    break;
                case "4":
                    Console.WriteLine("【删除课程】暂未实现");
                    break;
                case "5":
                    Console.WriteLine("【课程成绩排名】暂未实现");
                    break;
                default:
                    Console.WriteLine("无效选项：" + option + "，请输入 0~5");
                    break;
            }
        }
    }
}
