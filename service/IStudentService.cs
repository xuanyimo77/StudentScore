using StudentScoreSystem.pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.service
{
    internal interface IStudentService
    {
        List<Student> GetStudent();
        String AddStudents(List<Student> students);
        String AddStudent(Student student);

        void UpdateStudent(string id, string xh, dynamic parm);

        void FindStudentByName(String name,out Student student);
    }
}
