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
            Console.WriteLine("请输入排序规则（1课程号 2课程名 3必修优先）：");
            Console.WriteLine("     请选择：课程号      课程名称  性质  选课人数");
            Console.WriteLine("------------------------------------------------------------------------------");
        }
    }
}
