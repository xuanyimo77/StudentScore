using StudentScoreSystem.pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.dao
{
    internal interface ICourseDao
    {
        List<Course> GetCourses();
        String AddCourses(List<Course> students);
        bool UpdateCourses(string id, string option, object parm);

        bool DeleteCourses(string id);
    }
}
