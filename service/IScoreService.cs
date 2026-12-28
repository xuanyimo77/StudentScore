using StudentScoreSystem.pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.service
{
    internal interface IScoreService
    {
        String AddScores(List<Score> scores);

        List<Score> GetScores();

        // 某个学生的全部成绩（按学号查）
        List<Score> GetScoresByStudentId(string studentId);

        // 删除某个学生的全部成绩，返回删除条数
        int DeleteScoresByStudentId(string studentId);

        bool UpdateScore(string studentId, string courseCode, string option, object parm);
        int ReassignStudentId(string oldStudentId, string newStudentId);
        int ReassignCourseCode(string oldCourseCode, string newCourseCode);


    }
}
