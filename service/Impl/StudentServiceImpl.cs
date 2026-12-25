using StudentScoreSystem.dao;
using StudentScoreSystem.pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentScoreSystem.dao.Impl;

namespace StudentScoreSystem.service.Impl
{
    internal class StudentServiceImpl : IStudentService
    {
         IStudentDao studentDao =new StudentDaoImpl();

        public string AddStudent(Student student)
        {
            return studentDao.AddStudent(student);
        }

        public string AddStudents(List<Student> students)
        {
            return studentDao.AddStudents(students);
        }

        public List<Student> GetStudent()
        {
            return studentDao.GetStudents();
        }

        public void UpdateStudent(string id,String xh,dynamic parm)
        {
            studentDao.UpdateStudent(id,xh,parm);
        }

        public void FindStudentByName(string name,out Student student)
        {
            studentDao.FindStudentByName(name,out student);
        }

    }
}
