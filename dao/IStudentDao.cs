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

        bool UpdateStudent(string id,string xh,Object parm);

        // 按学号删除一条学生记录（只管 students.txt）
        bool DeleteStudent(string id);

        List<Student> FindStudentsByName(string name);
        Student? FindStudentById(string id);
        List<Student> FindStudentsByClassName(string keyword);
    }
}
