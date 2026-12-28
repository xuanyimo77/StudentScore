using StudentScoreSystem.dao;
using StudentScoreSystem.pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.service.Impl
{
    internal class ScoreServiceImpl : IScoreService
    {
        public IScoreDao scoreDao = new ScoreDaoImpl();
        public string AddScores(List<Score> scores)
        {
            return scoreDao.AddScores(scores);
        }

        public List<Score> GetScores()
        {
            return scoreDao.GetScores();
        }

        public List<Score> GetScoresByStudentId(string studentId)
        {
            return scoreDao.GetScoresByStudentId(studentId);
        }

        public int DeleteScoresByStudentId(string studentId)
        {
            return scoreDao.DeleteScoresByStudentId(studentId);
        }

        public int ReassignCourseCode(string oldCourseCode, string newCourseCode)
        {
            return scoreDao.ReassignCourseCode(oldCourseCode, newCourseCode);
        }

        public int ReassignStudentId(string oldStudentId, string newStudentId)
        {
            return scoreDao.ReassignStudentId(oldStudentId, newStudentId);
        }

        public bool UpdateScore(string studentId, string courseCode, string option, object parm)
        {
            return scoreDao.UpdateScore(studentId, courseCode, option, parm);
        }
    }
}
