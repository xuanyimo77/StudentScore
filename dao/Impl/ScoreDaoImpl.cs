using Microsoft.VisualBasic.FileIO;
using StudentScoreSystem.pojo;
using StudentScoreSystem.utill;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.dao
{
    internal class ScoreDaoImpl:IScoreDao
    {
         List<Score> scores = new List<Score>();

        public List<Score> GetScores()
        {
            scores.Clear();

            String line;
            using (StreamReader sr = new StreamReader(FinalConfig.scorePath, false))
            {
                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] s = line.Split("\t");
                    bool cj=Double.TryParse(s[2],out double value);;
                    if (DateTime.TryParseExact(s[3], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt) && cj)
                    {
                        Score score = new Score(s[0], s[1], value, dt);
                        scores.Add(score);
                    }
                    else {
                        Console.WriteLine("格式不匹配！");
                    }
                    
                }
                return scores;
            }
        }

        // 按学号取该生全部成绩（一个学生多门课，所以是 List）
        public List<Score> GetScoresByStudentId(string studentId)
        {
            List<Score> all = GetScores();
            if (string.IsNullOrWhiteSpace(studentId))
            {
                return new List<Score>();
            }

            string key = studentId.Trim();
            return all.Where(s => s.StudentId == key).ToList();
        }

        // 删除某个学生的全部成绩，返回删除条数
        public int DeleteScoresByStudentId(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
            {
                return 0;
            }

            string key = studentId.Trim();
            scores = GetScores();
            int removed = scores.RemoveAll(s => s.StudentId == key);
            if (removed == 0)
            {
                return 0;
            }

            AddScores(scores);
            return removed;
        }

        public String AddScores(List<Score> scores)
        {

            using (StreamWriter sw = new StreamWriter(FinalConfig.scorePath, false, new UTF8Encoding()))
            {
                var s=scores.Distinct().ToList();
                foreach (var item in s)
                {
                    sw.WriteLine(item);
                }
                sw.Flush();
            }
            return "添加成功";
        }



        public bool UpdateScore(string studentId, string courseCode, string option, object parm)
        {
            scores = GetScores();

            Score sc = scores.FirstOrDefault(s => s.StudentId == studentId && s.CourseCode == courseCode);
            if (sc == null)
            {
                return false;
            }

            switch (option)
            {
                case "value":
                    sc.Value = Convert.ToDouble(parm);
                    break;

                case "examDate":
                    sc.ExamDate = Convert.ToDateTime(parm);
                    break;

                default:
                    throw new ArgumentException($"不支持的字段：{option}", nameof(option));
            }

            AddScores(scores);
            return true;
        }

        public int ReassignStudentId(string oldStudentId, string newStudentId)
        {
            if (string.IsNullOrWhiteSpace(newStudentId))
            {
                throw new ArgumentException("新学号不能为空", nameof(newStudentId));
            }

            scores = GetScores();
            List<Score> hits = scores.Where(s => s.StudentId == oldStudentId).ToList();
            if (hits.Count == 0)
            {
                return 0;
            }

            foreach (Score s in hits)
            {
                s.StudentId = newStudentId;
            }

            AddScores(scores);
            return hits.Count;

        }

        public int ReassignCourseCode(string oldCourseCode, string newCourseCode)
        {
            if (string.IsNullOrWhiteSpace(newCourseCode))
            {
                throw new ArgumentException("新课程号不能为空", nameof(newCourseCode));
            }

            scores = GetScores();
            List<Score> hits = scores.Where(s => s.CourseCode == oldCourseCode).ToList();
            if (hits.Count == 0)
            {
                return 0;
            }

            foreach (Score s in hits)
            {
                s.CourseCode = newCourseCode;
            }

            AddScores(scores);
            return hits.Count;
        }
    }
}

