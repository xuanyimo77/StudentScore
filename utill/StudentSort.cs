using StudentScoreSystem.pojo;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.utill
{
    internal class StudentSort
    {
        public static List<Student> StudentSort1(string option, List<Student> students) {
            var result = new List<Student>();
            switch (option) {
                case "1":
                    result=students.OrderBy(x => x.Id).ToList(); break;
                case "2":
                    result = students.OrderBy(x => x.Name).ToList(); break;
                case "3":
                    result = students.OrderBy(x => x.ClassName).ToList(); break;
                case "4": 
                    result = students.OrderBy(x => x.Age).ToList(); break;
                case "5":
                    result = students.OrderBy(x => x.EnrollYear).ToList(); break;
                default:
                    result = null; break;
            }
            return result;

        }

        // 课程排序：1课程号 2课程名 3必修优先（必修在前，同类型按课程号）
        public static List<Course> StudentSort1(string option, List<Course> courses) {
            if (courses == null) {
                return new List<Course>();
            }

            switch (option) {
                case "1":
                    return courses.OrderBy(c => c.Id).ToList();
                case "2":
                    return courses.OrderBy(c => c.Name, StringComparer.Create(CultureInfo.GetCultureInfo("zh-CN"), false)).ToList();
                case "3":
                    return courses.OrderByDescending(c => c.IsRequired).ThenBy(c => c.Id).ToList();
                default:
                    return null;
            }
        }
    }
}
