using StudentScoreSystem.dao;
using StudentScoreSystem.dao.Impl;
using StudentScoreSystem.pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.service.Impl
{
    internal class CourseServiceImpl : ICourseService
    {
        ICourseDao courseDao = new CourseDaoImpl();
        public string AddCourses(List<Course> students)
        {
            return courseDao.AddCourses(students);
        }

        public bool DeleteCourses(string id)
        {
            return courseDao.DeleteCourses(id);
        }

        public List<Course> GetCourses()
        {
            return courseDao.GetCourses();
        }

        public void UpdateCourses(string id, string option, object parm)
        {
             courseDao.UpdateCourses(id, option, parm);
        }
    }
}
