using StudentScoreSystem.pojo;
using StudentScoreSystem.service;
using StudentScoreSystem.service.Impl;
using StudentScoreSystem.utill;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.view
{
    internal class StudentView
    {
        static IStudentService studentService = new StudentServiceImpl();
        static IScoreService scoreService = new ScoreServiceImpl();
        static ICourseService courseService = new CourseServiceImpl();


        public static void showMain() {
            Console.WriteLine("==============================================================");
            Console.WriteLine("                 学  生  成  绩  管  理  系  统    v1.0");
            Console.WriteLine("              student  Score  Management  System    ");
            Console.WriteLine("==============================================================");
            Console.WriteLine("     1.学生管理              2.课程管理");
            Console.WriteLine("     3.成绩管理              4.统计报表");
            Console.WriteLine("     0.退出系统              ");
            Console.WriteLine("==============================================================");
        }
        public static void studentManagement() {
            Console.WriteLine("【学生管理】");
            Console.WriteLine("------------------------------------------------------------------------------");
            Console.WriteLine("     1.学生列表              2.添加学生");
            Console.WriteLine("     3.修改学生              4.删除学生");
            Console.WriteLine("     5.查找学生（学号/姓名/班级）  6.查询学生成绩");
            Console.WriteLine("     0.返回上级");
            Console.WriteLine("------------------------------------------------------------------------------");
        }

        public static void ShowStudent() {
            Console.WriteLine("【学生列表】");
            Console.WriteLine("------------------------------------------------------------------------------");
            Console.WriteLine("     按什么排序？1 学号  2 姓名  3 班级  4 年龄（大在前）  5 入学年份");
            Console.WriteLine("     请选择：学号      姓名  性别  年龄  班级      入学年份");
            Console.WriteLine("------------------------------------------------------------------------------");
        }

        public static void ShowStudentDelete()
        {
            Console.Write("请输入要删除的学号（8位）：");
            string id = (Console.ReadLine() ?? "").Trim();

            Student stu = studentService.FindStudentById(id);
            if (stu == null)
            {
                Console.WriteLine("没有学号为 " + id + " 的学生");
                return;
            }

            List<Score> scores = scoreService.GetScoresByStudentId(id);

            Console.WriteLine("------------------------------------------------------------------------------");
            Console.WriteLine("要删除的学生：" + stu);
            Console.WriteLine("该生成绩记录：" + scores.Count + " 条");
            foreach (Score s in scores)
            {
                Console.WriteLine("    " + s.CourseCode + "\t" + s.Value + "\t" + s.ExamDateText);
            }
            Console.WriteLine("------------------------------------------------------------------------------");

            // 规则：删学生必须连同该生成绩一起删，避免 scores.txt 里留下孤儿记录
            Console.Write("确认删除该学生及其 " + scores.Count + " 条成绩？该操作不可撤销 (y/N)：");
            string sure = (Console.ReadLine() ?? "").Trim().ToLower();
            if (sure != "y" && sure != "yes")
            {
                Console.WriteLine("已取消");
                return;
            }

            try
            {
                bool ok = studentService.DeleteStudentSafe(id, true);
                if (!ok)
                {
                    Console.WriteLine("删除失败，数据未变动");
                    return;
                }

                Console.WriteLine("√ 已删除学生 " + id + "（" + stu.Name + "）");
                Console.WriteLine("同时删除了 " + scores.Count + " 条成绩记录");
            }
            catch (Exception ex)
            {
                Console.WriteLine("✗ 删除失败：" + ex.Message);
                Console.WriteLine("已从备份回滚：");
                Console.WriteLine("  " + FinalConfig.studentBakPath);
                Console.WriteLine("  " + FinalConfig.scoreBakPath);
            }
            Console.WriteLine("------------------------------------------------------------------------------");
        }


        public static void ShowStudentUpdate()
        {
            Console.Write("请输入要修改的学号（8位）：");
            string id = (Console.ReadLine() ?? "").Trim();

            Student stu = studentService.FindStudentById(id);
            if (stu == null)
            {
                Console.WriteLine("没有学号为 " + id + " 的学生");
                return;
            }

            Console.WriteLine("当前信息：" + stu);
            Console.WriteLine("------------------------------------------------------------------------------");
            Console.WriteLine("     1.姓名   2.性别   3.年龄   4.班级   5.入学年份   6.学号（会同步改成绩表）");
            Console.Write("请选择要修改的字段：");
            string field = (Console.ReadLine() ?? "").Trim();

            string option;
            object newValue;

            switch (field)
            {
                case "1":
                    option = "name";
                    Console.Write("新姓名：");
                    newValue = (Console.ReadLine() ?? "").Trim();
                    break;

                case "2":
                    option = "gender";
                    Console.Write("新性别（男/女）：");
                    string gender = (Console.ReadLine() ?? "").Trim();
                    if (gender != "男" && gender != "女")
                    {
                        Console.WriteLine("性别只能是 男 或 女，已取消");
                        return;
                    }
                    newValue = gender;
                    break;

                case "3":
                    option = "age";
                    Console.Write("新年龄（1~120）：");
                    if (!int.TryParse((Console.ReadLine() ?? "").Trim(), out int age) || age < 1 || age > 120)
                    {
                        Console.WriteLine("年龄不合法，已取消");
                        return;
                    }
                    newValue = age;
                    break;

                case "4":
                    option = "className";
                    Console.Write("新班级：");
                    newValue = (Console.ReadLine() ?? "").Trim();
                    break;

                case "5":
                    option = "enrollYear";
                    Console.Write("新入学年份（如2023）：");
                    if (!int.TryParse((Console.ReadLine() ?? "").Trim(), out int enrollYear))
                    {
                        Console.WriteLine("入学年份必须是数字，已取消");
                        return;
                    }
                    newValue = enrollYear;
                    break;

                case "6":
                    option = "id";
                    Console.Write("新学号（8位）：");
                    string newId = (Console.ReadLine() ?? "").Trim();
                    if (newId.Length != 8)
                    {
                        Console.WriteLine("学号必须8位，已取消");
                        return;
                    }
                    if (studentService.GetStudents().Any(s => s.Id == newId))
                    {
                        Console.WriteLine("新学号 " + newId + " 已被占用，已取消");
                        return;
                    }
                    newValue = newId;
                    Console.WriteLine("注意：改学号会同时修改 scores.txt 中该生的所有成绩记录");
                    break;

                default:
                    Console.WriteLine("无效的字段选择");
                    return;
            }

            Console.WriteLine("------------------------------------------------------------------------------");
            Console.Write("确认修改？(y/N)：");
            string sure = (Console.ReadLine() ?? "").Trim().ToLower();
            if (sure != "y" && sure != "yes")
            {
                Console.WriteLine("已取消");
                return;
            }

            try
            {
                bool ok = studentService.UpdateStudentSafe(id, option, newValue);
                if (!ok)
                {
                    Console.WriteLine("修改失败，数据未变动");
                    return;
                }

                Console.WriteLine("√ 修改成功");
                if (option == "id")
                {
                    Console.WriteLine("成绩表中的学号已同步为 " + Convert.ToString(newValue));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("✗ 修改失败：" + ex.Message);
                Console.WriteLine("已从备份回滚：");
                Console.WriteLine("  " + FinalConfig.studentBakPath);
                Console.WriteLine("  " + FinalConfig.scoreBakPath);
            }
            Console.WriteLine("------------------------------------------------------------------------------");
        }


        public static void ShowFindStudent()
        {
            Console.WriteLine("【查找学生】");
            Console.WriteLine("------------------------------------------------------------------------------");
            Console.WriteLine("     1.按学号（精确）   2.按姓名（可只输一个字）   3.按班级（关键字）");
            Console.Write("请选择查找方式：");
            string way = (Console.ReadLine() ?? "").Trim();

            switch (way)
            {
                case "1":
                    ShowFindById();
                    break;
                case "2":
                    ShowFindByName();
                    break;
                case "3":
                    ShowFindByClassName();
                    break;
                default:
                    Console.WriteLine("无效的查找方式，已返回");
                    break;
            }
            Console.WriteLine("------------------------------------------------------------------------------");
        }

        private static void ShowFindById()
        {
            Console.Write("请输入学号（8位）：");
            string id = (Console.ReadLine() ?? "").Trim();

            Student stu = studentService.FindStudentById(id);
            if (stu == null)
            {
                Console.WriteLine("没有学号为 " + id + " 的学生");
                return;
            }

            Console.WriteLine("学号\t姓名\t性别\t年龄\t班级\t入学年份");
            Console.WriteLine(stu);
        }

        private static void ShowFindByName()
        {
            Console.Write("请输入姓名或姓名的一部分（如 李）：");
            string name = (Console.ReadLine() ?? "").Trim();
            PrintStudents(studentService.FindStudentsByName(name));
        }

        private static void ShowFindByClassName()
        {
            Console.Write("请输入班级关键字（如 2301 / 计科 / 软工）：");
            string keyword = (Console.ReadLine() ?? "").Trim();
            PrintStudents(studentService.FindStudentsByClassName(keyword));
        }

        public static void ShowStudentScore()
        {
            Console.Write("请输入学号（8位）：");
            string id = (Console.ReadLine() ?? "").Trim();

            // 先确认这个学号存在，不存在就别继续查成绩了
            Student stu = studentService.FindStudentById(id);
            if (stu == null)
            {
                Console.WriteLine("没有学号为 " + id + " 的学生");
                return;
            }

            List<Score> scores = scoreService.GetScoresByStudentId(id);

            // 课程号 → 课程名，成绩表里只存课程号，显示课程名才有意义
            Dictionary<string, string> courseNames = new Dictionary<string, string>();
            foreach (Course c in courseService.GetCourses())
            {
                if (!courseNames.ContainsKey(c.Id))
                {
                    courseNames[c.Id] = c.Name;
                }
            }

            Console.WriteLine("【" + stu.Id + " " + stu.Name + " 的课程成绩】");
            Console.WriteLine("------------------------------------------------------------------------------");

            if (scores.Count == 0)
            {
                Console.WriteLine("该生暂无成绩记录");
                Console.WriteLine("------------------------------------------------------------------------------");
                return;
            }

            Console.WriteLine("序号\t课程号\t课程名\t\t成绩\t考试日期");
            int index = 0;
            foreach (Score s in scores.OrderBy(s => s.CourseCode))
            {
                index++;
                string courseName;
                if (!courseNames.TryGetValue(s.CourseCode, out courseName))
                {
                    courseName = "（课程表里没有）";
                }

                Console.WriteLine(index + "\t" + s.CourseCode + "\t" + courseName + "\t" + s.Value + "\t" + s.ExamDateText);
            }

            // 统计：条数、总分、平均分、及格情况
            double total = scores.Sum(s => s.Value);
            double average = total / scores.Count;
            int passCount = scores.Count(s => s.Value >= 60);

            Console.WriteLine("------------------------------------------------------------------------------");
            Console.WriteLine("课程条数：" + scores.Count + " 门");
            Console.WriteLine("总分：" + total.ToString("0.##"));
            Console.WriteLine("平均分：" + average.ToString("0.##"));
            Console.WriteLine("及 格：" + passCount + " 门    不及格：" + (scores.Count - passCount) + " 门");
            Console.WriteLine("------------------------------------------------------------------------------");
        }

        private static void PrintStudents(List<Student> hit)
        {
            if (hit == null || hit.Count == 0)
            {
                Console.WriteLine("没有找到匹配的学生");
                List<string> classes = studentService.GetStudents()
                    .Select(s => s.ClassName)
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .Distinct()
                    .ToList();
                if (classes.Count > 0)
                {
                    Console.WriteLine("现有班级：" + string.Join("、", classes));
                }
                return;
            }

            Console.WriteLine("共找到 " + hit.Count + " 条：");
            Console.WriteLine("学号\t姓名\t性别\t年龄\t班级\t入学年份");
            foreach (Student s in hit)
            {
                Console.WriteLine(s);
            }
        }

        public static void ShowStudentAdd()
        {
            // 每次都从文件现取，保证"已有班级"和建议学号是最新的
            List<Student> students = studentService.GetStudents();

            List<String> classes = students
                .Select(s => s.ClassName)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .ToList();

            Console.WriteLine("【添加学生】");
            Console.WriteLine("------------------------------------------------------------------------------");

            string suggestId = NextStudentId(students);
            Console.Write("建议学号：" + suggestId + "（直接回车使用建议值，或手动输入8位学号）：");
            string inputId = (Console.ReadLine() ?? "").Trim();
            string idText = inputId.Length == 0 ? suggestId : inputId;

            Console.Write("姓名：");
            string name = (Console.ReadLine() ?? "").Trim();

            Console.Write("性别（男/女）：");
            string gender = (Console.ReadLine() ?? "").Trim();

            Console.Write("年龄（1~120）：");
            int age = 0;
            bool ageOk = false;
            for (int i = 0; i < 3 && !ageOk; i++)
            {
                if (i > 0)
                {
                    Console.Write("年龄必须是 1~120 的数字，请重新输入：");
                }
                ageOk = int.TryParse((Console.ReadLine() ?? "").Trim(), out age) && age >= 1 && age <= 120;
            }
            if (!ageOk)
            {
                Console.WriteLine("年龄输入无效，已取消添加");
                return;
            }

            Console.WriteLine("已有班级：" + string.Join(",", classes));
            Console.Write("班级：");
            string className = (Console.ReadLine() ?? "").Trim();

            Console.Write("入学年份（如2023）：");
            int enrollYear = 0;
            bool yearOk = false;
            for (int i = 0; i < 3 && !yearOk; i++)
            {
                if (i > 0)
                {
                    Console.Write("入学年份必须是数字，请重新输入：");
                }
                yearOk = int.TryParse((Console.ReadLine() ?? "").Trim(), out enrollYear);
            }
            if (!yearOk)
            {
                Console.WriteLine("入学年份输入无效，已取消添加");
                return;
            }

            if (students.Any(s => s.Id == idText))
            {
                Console.WriteLine("学号 " + idText + " 已存在，本次未添加");
                Console.WriteLine("------------------------------------------------------------------------------");
                return;
            }

            try
            {
                Student student = new Student(idText, name, gender == "男", age, className, enrollYear);
                studentService.AddStudent(student);
                Console.WriteLine("√已添加学生 " + name + "（学号 " + idText + "）");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("✗ 添加失败：" + ex.Message);
            }
            Console.WriteLine("------------------------------------------------------------------------------");
        }

        private static string NextStudentId(List<Student> students)
        {
            if (students == null || students.Count == 0)
            {
                return "20230001";
            }

            long max = 0;
            foreach (Student s in students)
            {
                if (long.TryParse(s.Id, out long v) && v > max)
                {
                    max = v;
                }
            }

            return max == 0 ? "20230001" : (max + 1).ToString();
        }

    }
}
