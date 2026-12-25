using StudentScoreSystem.pojo;
using StudentScoreSystem.utill;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentScoreSystem.dao.Impl
{
    internal class StudentDaoImpl : IStudentDao
    {
         List<Student> students = new List<Student>();

        public  List<Student> GetStudents() {

            string line;
            using (StreamReader sr = new StreamReader(FinalConfig.studentPath, false)) {
                while ((line = sr.ReadLine()) != null) {
                    string[] s = line.Split("\t");
                    bool gender = s[2] =="男";
                    Student student = new Student(s[0], s[1], gender, int.Parse(s[3]), s[4], int.Parse(s[5]));
                    students.Add(student);
                }
                return students;
            }
        }

        public  string AddStudents(List<Student> students) {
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
        public bool UpdateStudent(string id,string xh,dynamic parm)
        {
            List<Student> lists = GetStudents();
            bool existsId= lists.Any(x => x.Id==id);
            if (!existsId) {
                return false;
            }
			var stu = lists.FirstOrDefault(s => s.Id == id);
			switch (xh) {
                case "name":
					if (stu != null)
					{
						stu.Name = parm;
					}
					break;
				case "gender":
					if (stu != null)
					{
						stu.Gender = parm;
					}
					break;
				case "age":
					if (stu != null)
					{
						stu.Age = parm;
					}
					break;
				case "className":
					if (stu != null)
					{
						stu.ClassName = parm;
					}
					break;
			}
            AddStudents(lists);
            return true;

        }

        public bool FindStudentByName(string name,out Student student)
        {
            List<Student> students = GetStudents();
            student=students.FirstOrDefault(item => item.Name.Equals(name));
            return student != null;

        }
    }
}
