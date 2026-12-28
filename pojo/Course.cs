using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.pojo
{
    public class Course
    {
        private String _id;  //课程id
        private String _name;  //课程名
        private bool _isRequired; //必修/选修
        public string Id { get { return _id; }set {
                if (String.IsNullOrWhiteSpace(value)) {
                    throw new ArgumentException("课程号不能为空");
                }
                _id = value; } }
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 20)
                {
                    throw new ArgumentException("课程名输入不合法！");
                }
                _name = value;
            }
        }
        public bool IsRequired { get { return _isRequired; } set { _isRequired = value; } }
        // 给界面显示用：bool 直接绑表格会显示 True/False
        public string RequiredText { get { return _isRequired ? "必修" : "选修"; } }
        public Course() { }

        public Course(string id, string name, bool required)
        {
            Id = id;
            Name = name;
            IsRequired = required;
        }

        public override string ToString()
        {
            return Id + "\t" + Name + "\t" + (IsRequired ? "必修" : "选修");
        }

        public bool Equals(Course? other)
        {
            if (other is null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return Id == other.Id&& string.Equals(Name, other.Name, StringComparison.Ordinal);
        }
        public override bool Equals(object? obj)
        {
            return Equals(obj as Course);
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name);
        }
    }
}
