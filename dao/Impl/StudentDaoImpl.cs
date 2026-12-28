using StudentScoreSystem.pojo;
using StudentScoreSystem.utill;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.dao.Impl
{
    internal class StudentDaoImpl : IStudentDao
    {
        List<Student> students = new List<Student>();

        public List<Student> GetStudents() {
            // 关键：每次读文件前清空，否则第二次调用会把文件内容重复追加一遍
            students.Clear();

            string line;
            using (StreamReader sr = new StreamReader(FinalConfig.studentPath, false)) {
                while ((line = sr.ReadLine()) != null) {
                    // 跳过空行：文件末尾多一个换行就会读到 ""，直接 Split 会让 s[0] 为空 → Student 构造抛异常
                    if (string.IsNullOrWhiteSpace(line)) {
                        continue;
                    }

                    string[] s = line.Split("\t");
                    bool gender = s[2] =="男";
                    Student student = new Student(s[0], s[1], gender, int.Parse(s[3]), s[4], int.Parse(s[5]));
                    students.Add(student);
                }
                return students;
            }
        }

        public string AddStudents(List<Student> students) {
            using (StreamWriter sw=new StreamWriter(FinalConfig.studentPath,false,new UTF8Encoding())) {
                foreach (var item in students)
                {
                    sw.WriteLine(item);
                }
                sw.Flush();
            }
            return "添加成功";
        }

        public string AddStudent(Student student)
        {
            using (StreamWriter sw = new StreamWriter(FinalConfig.studentPath, true, new UTF8Encoding()))
            {
                sw.WriteLine(student);
                sw.Flush();
            }
            return "添加成功";
        }

        public bool UpdateStudent(string id,string xh,object parm)
        {
            List<Student> lists = GetStudents();
            bool existsId= lists.Any(x => x.Id==id);
            if (!existsId) {
                return false;
            }
            var stu = lists.FirstOrDefault(s => s.Id == id);
            string p=Convert.ToString(parm);
            switch (xh) {
                case "id":
                    if (stu != null)
                    {
                        stu.Id = p;
                    }
                    break;
                case "name":
                    if (stu != null)
                    {
                        stu.Name = p;
                    }
                    break;
                case "gender":
                    if (stu != null)
                    {
                        stu.Gender =p=="男";
                    }
                    break;
                case "age":
                    if (stu != null)
                    {
                        stu.Age = Convert.ToInt32(p);
                    }
                    break;
                case "className":
                    if (stu != null)
                    {
                        stu.ClassName = p;
                    }
                    break;
                case "enrollYear":
                    if (stu != null)
                    {
                        stu.EnrollYear = Convert.ToInt32(p);
                    }
                    break;
                default:
                    throw new ArgumentException($"不支持的字段：{xh}", nameof(xh));
            }
            AddStudents(lists);
            return true;
        }

        // 按学号删除学生：读全量 → 移除 → 整份写回
        public bool DeleteStudent(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            string key = id.Trim();
            List<Student> lists = GetStudents();
            int removed = lists.RemoveAll(s => s.Id == key);
            if (removed == 0)
            {
                return false;
            }

            AddStudents(lists);
            return true;
        }

        // 按姓名查
        public List<Student> FindStudentsByName(string name)
        {
            List<Student> lists = GetStudents();
            if (string.IsNullOrWhiteSpace(name))
            {
                return new List<Student>();
            }

            string key = name.Trim();
            return lists.Where(s => s.Name != null && s.Name.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }

        // 按学号查
        public Student? FindStudentById(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            string key = id.Trim();
            return GetStudents().FirstOrDefault(s => s.Id == key);
        }

        // 按班级关键字模糊查
        public List<Student> FindStudentsByClassName(string keyword)
        {
            List<Student> lists = GetStudents();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new List<Student>();
            }

            string key = keyword.Trim();
            return lists.Where(s => !string.IsNullOrEmpty(s.ClassName)
                                 && s.ClassName.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
                        .ToList();
        }
    }
}
