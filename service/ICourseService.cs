using StudentScoreSystem.pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.service
{
    internal interface ICourseService
    {
        List<Course> GetCourses();
        String AddCourses(List<Course> students);

        void UpdateCourses(string id, string option, object parm);
        bool DeleteCourses(string id);
    }
}
