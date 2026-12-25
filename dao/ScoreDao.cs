using StudentScoreSystem.pojo;
using StudentScoreSystem.utill;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.dao
{
    internal class ScoreDao
    {
        static List<Score> scores = new List<Score>();

        public static List<Score> GetScores()
        {

            String line;
            using (StreamReader sr = new StreamReader(FinalConfig.scorePath, false))
            {
                while ((line = sr.ReadLine()) != null)
                {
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

        public static String AddStudents(List<Score> scores)
        {
            using (StreamWriter sw = new StreamWriter(FinalConfig.scorePath, false, new UTF8Encoding()))
            {
                foreach (var item in scores)
                {
                    sw.WriteLine(item);
                }
                sw.Flush();
            }
            return "添加成功";
        }
    }
}

