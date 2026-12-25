using StudentScoreSystem.pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.dao
{
    internal interface IStudentDao
    {
        List<Student> GetStudents();
        String AddStudents(List<Student> students);
        String AddStudent(Student student);

        bool UpdateStudent(string id,string xh,dynamic parm);
        bool FindStudentByName(String name,out Student student);

    }
}
