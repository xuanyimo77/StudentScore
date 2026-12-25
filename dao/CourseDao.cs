using StudentScoreSystem.pojo;
using StudentScoreSystem.utill;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.dao
{
    internal class CourseDao
    {
        static List<Course> courses = new List<Course>();

        public static List<Course> GetCourses()
        {

            String line;
            using (StreamReader sr = new StreamReader(FinalConfig.coursePath, false))
            {
                while ((line = sr.ReadLine()) != null)
                {
                    string[] s = line.Split("\t");
                    bool isRequired = s[2] == "必修";
                    Course course = new Course(s[0], s[1],isRequired);
                    courses.Add(course);
                }
                return courses;
            }
        }

        public static String AddCourses(List<Course> students)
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
    }
}
