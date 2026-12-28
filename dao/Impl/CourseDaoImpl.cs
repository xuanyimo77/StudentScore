using StudentScoreSystem.pojo;
using StudentScoreSystem.utill;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.dao.Impl
{
    internal class CourseDaoImpl : ICourseDao
    {
        static List<Course> courses = new List<Course>();

        public List<Course> GetCourses()
        {
            courses.Clear();

            string line;
            using (StreamReader sr = new StreamReader(FinalConfig.coursePath, false))
            {
                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] s = line.Split("\t");
                    bool isRequired = s[2] == "必修";
                    Course course = new Course(s[0], s[1],isRequired);
                    courses.Add(course);
                }
                return courses;
            }
        }

        public string AddCourses(List<Course> students)
        {
            using (StreamWriter sw = new StreamWriter(FinalConfig.coursePath, false, new UTF8Encoding()))
            {
                foreach (var item in students)
                {
                    sw.WriteLine(item);
                }
                sw.Flush();
            }
            return "添加成功";
        }

        public bool UpdateCourses(string id, string option, object parm)
        {
            courses=GetCourses();
            var course = courses.FirstOrDefault(x=>x.Id==id);
            if (course==null) return false;
            string p = Convert.ToString(parm);
            if (string.IsNullOrEmpty(p)) return false;
            switch (option) {
                case"name":
                    course.Name = p; break;
                case "Required":
                    course.IsRequired = p=="必修"; break;
                default:
                    throw new ArgumentException($"不支持的字段：{option}", nameof(option));
            }
            AddCourses(courses);
            return true;
        }

        public bool DeleteCourses(string id)
        {
            courses = GetCourses();
            var course = courses.FirstOrDefault(x => x.Id == id);
            if (course == null) return false;
            courses.Remove(course);
            AddCourses(courses);   // 关键：删完要写回文件，否则只在内存里删掉了
            return true;
        }
    }
}
