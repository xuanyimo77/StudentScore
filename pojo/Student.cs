using StudentScoreSystem.pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.pojo
{
    public class Student
    {
        private string _id;
        private string _name;
        private bool _gender;
        private int _age;
        private string _className;
        private int _enrollYear;
        public string Id { get { return _id; } set {
                // 先判空再取 Length，否则 value 为 null 时先抛 NullReferenceException
                if (string.IsNullOrWhiteSpace(value)) {
                    throw new ArgumentException("学号不能为空");
                }
                if (value.Length != 8) {
                    throw new ArgumentException("学号必须是8位");
                }
                _id = value;
                 } }
        public string Name { get { return _name; } set {
                // 原来是 &&（空值且长度<=20 才报错），逻辑反了
                if (string.IsNullOrWhiteSpace(value) || value.Length > 20) {
                    throw new ArgumentException("姓名输入不合法！");
                }
                _name = value;
            } }
        // 给界面显示用：Gender 是 bool，直接绑到表格会显示 True/False
        public string GenderText { get { return _gender ? "男" : "女"; } }
        public bool Gender { get { return _gender; } set { _gender = value; } }
        public int Age { get { return _age; } set { _age = value; } }
        public string ClassName { get { return _className; } set { _className = value; } }
        public int EnrollYear { get { return _enrollYear; } set { _enrollYear = value; } }

        public Student() { }

        public Student(string id, string name, bool gender, int age, string className, int enrollYear)
        {
            Id = id;
            Name = name;
            Gender = gender;
            Age = age;
            ClassName = className;
            EnrollYear = enrollYear;
        }

        public override string ToString()
        {
            return Id + "\t" + Name + "\t" + (Gender?"男":"女") + "\t" + Age + "\t" + ClassName + "\t" + EnrollYear;
        }

        public bool Equals(Student? other)
        {
            if (other is null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return Id == other.Id
                && string.Equals(Name, other.Name, StringComparison.Ordinal);
        }
        public override bool Equals(object? obj)
        {
            return Equals(obj as Student);
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Id,Name);
        }
    }
}
