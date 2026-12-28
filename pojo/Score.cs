using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace StudentScoreSystem.pojo
{
    public class Score
    {
        private String _studentId;  //学生ID
        private String _courseCode;  //课程ID
        private double _value;      //成绩
        private DateTime _examDate;   //考试时间
        public string StudentId
        {
            get { return _studentId; }
            set
            {
                if (String.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("学号不能为空");
                }
                _studentId = value;
            }
        }
        public string CourseCode
        {
            get { return _courseCode; }
            set
            {
                if (String.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("课程号不能为空");
                }
                _courseCode = value;
            }
        }
        public double Value { get { return _value; } set { _value = value; } }

        public DateTime ExamDate { get { return _examDate; } set { _examDate = value; } }

        // 给界面显示用：日期按 yyyy-MM-dd 显示
        public string ExamDateText
        {
            get { return _examDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }
        public Score() { }

        public Score(string studentId, string courseCode, double value, DateTime examDate)
        {
            StudentId = studentId;
            CourseCode = courseCode;
            Value = value;
            ExamDate = examDate;
        }
        public override string ToString()
        {
            
            return StudentId + "\t" + CourseCode + "\t" + Value+"\t"+ ExamDate.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);
        }

        public bool Equals(Score? other)
        {
            if (other is null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return string.Equals(StudentId, other.StudentId, StringComparison.Ordinal) && string.Equals(CourseCode, other.CourseCode, StringComparison.Ordinal);
        }
        public override bool Equals(object? obj)
        {
            // 原来是 as Course，永远转不成 Score，等于所有比较都失效
            return Equals(obj as Score);
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(StudentId, CourseCode);
        }
    }
}
