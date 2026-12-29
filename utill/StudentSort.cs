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
    }
}
