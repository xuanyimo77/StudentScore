using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace StudentScoreSystem.utill
{
    internal static class FinalConfig
    {
        public static readonly String studentPath = Path.Combine("D:\\Desktop\\yyx\\WPFTest\\StudentScoreSystem\\data","students.txt");
        public static readonly String coursePath = Path.Combine("D:\\Desktop\\yyx\\WPFTest\\StudentScoreSystem\\data", "courses.txt");
        public static readonly String scorePath = Path.Combine("D:\\Desktop\\yyx\\WPFTest\\StudentScoreSystem\\data", "scores.txt");
        public static readonly String studentBakPath = Path.Combine("D:\\Desktop\\yyx\\WPFTest\\StudentScoreSystem\\data","students.txt.bak");
        public static readonly String courseBakPath = Path.Combine("D:\\Desktop\\yyx\\WPFTest\\StudentScoreSystem\\data", "courses.txt.bak");
        public static readonly String scoreBakPath = Path.Combine("D:\\Desktop\\yyx\\WPFTest\\StudentScoreSystem\\data", "scores.txt.bak");
        
    }
}
