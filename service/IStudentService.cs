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
        List<Student> GetStudents();
        String AddStudents(List<Student> students);
        String AddStudent(Student student);

        void UpdateStudent(string id, string xh, Object parm);

        // 带备份回滚的修改：改学号时会级联改成绩表，任何一步失败就两张表一起还原
        bool UpdateStudentSafe(string id, string option, object parm);

        // 带备份回滚的删除：alsoDeleteScores=true 时连同该生成绩一起删
        bool DeleteStudentSafe(string id, bool alsoDeleteScores);

        List<Student> FindStudentsByName(String name);
        Student? FindStudentById(String id);
        List<Student> FindStudentsByClassName(String keyword);
    }
}
