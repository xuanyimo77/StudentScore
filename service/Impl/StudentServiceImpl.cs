using StudentScoreSystem.dao;
using StudentScoreSystem.pojo;
using StudentScoreSystem.utill;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentScoreSystem.dao.Impl;

namespace StudentScoreSystem.service.Impl
{
    internal class StudentServiceImpl : IStudentService
    {
         IStudentDao studentDao =new StudentDaoImpl();
         IScoreDao scoreDao = new ScoreDaoImpl();

        public string AddStudent(Student student)
        {
            return studentDao.AddStudent(student);
        }

        public string AddStudents(List<Student> students)
        {
            return studentDao.AddStudents(students);
        }

        public List<Student> GetStudents()
        {
            return studentDao.GetStudents();
        }

        public void UpdateStudent(string id,String xh,Object parm)
        {
            studentDao.UpdateStudent(id,xh,parm);
        }


        public bool UpdateStudentSafe(string id, string option, object parm)
        {
            // 1) 先留后路：两张表都备份到 FinalConfig 指定的 .bak 路径
            bool hasStudentBak = FileBackup.Backup(FinalConfig.studentPath, FinalConfig.studentBakPath);
            bool hasScoreBak = FileBackup.Backup(FinalConfig.scorePath, FinalConfig.scoreBakPath);

            if (!hasStudentBak)
            {
                throw new FileNotFoundException("学生数据文件不存在，无法修改", FinalConfig.studentPath);
            }

            try
            {
                // 2) 改学生表
                bool ok = studentDao.UpdateStudent(id, option, parm);
                if (!ok)
                {
                    throw new InvalidOperationException($"学号 {id} 不存在，未做任何修改");
                }

                // 3) 改的是学号 → 成绩表里的学号要跟着改
                if (option == "id")
                {
                    string newId = Convert.ToString(parm);
                    scoreDao.ReassignStudentId(id, newId);
                }

                return true;
            }
            catch
            {
                // 4) 任何一步失败：回滚
                FileBackup.Restore(FinalConfig.studentBakPath, FinalConfig.studentPath);
                if (hasScoreBak)
                {
                    FileBackup.Restore(FinalConfig.scoreBakPath, FinalConfig.scorePath);
                }

                throw;
            }
        }

        public bool DeleteStudentSafe(string id, bool alsoDeleteScores)
        {
            bool hasStudentBak = FileBackup.Backup(FinalConfig.studentPath, FinalConfig.studentBakPath);
            bool hasScoreBak = FileBackup.Backup(FinalConfig.scorePath, FinalConfig.scoreBakPath);

            if (!hasStudentBak)
            {
                throw new FileNotFoundException("学生数据文件不存在，无法删除", FinalConfig.studentPath);
            }

            try
            {
                bool ok = studentDao.DeleteStudent(id);
                if (!ok)
                {
                    throw new InvalidOperationException($"学号 {id} 不存在，未做任何删除");
                }

                if (alsoDeleteScores)
                {
                    scoreDao.DeleteScoresByStudentId(id);
                }

                return true;
            }
            catch
            {
                FileBackup.Restore(FinalConfig.studentBakPath, FinalConfig.studentPath);
                if (hasScoreBak)
                {
                    FileBackup.Restore(FinalConfig.scoreBakPath, FinalConfig.scorePath);
                }

                throw;
            }
        }

        public List<Student> FindStudentsByName(string name)
        {
            return studentDao.FindStudentsByName(name);
        }

        public Student? FindStudentById(string id)
        {
            return studentDao.FindStudentById(id);
        }

        public List<Student> FindStudentsByClassName(string keyword)
        {
            return studentDao.FindStudentsByClassName(keyword);
        }

    }
}
