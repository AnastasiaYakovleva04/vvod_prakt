using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yakovleva_pr1
{
    class Student
    {
        private string Name { get; set; }
        private string Surname { get; set; }
        private int Age { get; set; }
        public static List<Student> students = new List<Student>();

        public Student(string name, string surname, int age)
        {
            Name = name;
            Surname = surname;
            Age = age;
        }

        public string Info()
        {
            return $"{Surname} {Name}. Возраст: {Age}";
        }

        public static void ValidName(string str)
        {
            for (int i = 0; i < str.Length; i++)
            {
                if (!char.IsLetter(str[i]))
                    throw new Exception("Неверный ввод данных. В полях имя и фамилия должны" +
                        " содержаться только буквы");
            }
        }
        public static void AddStudent(Student stud)
        {
            students.Add(stud);
        }
        public static Student OlderStudent()
        {
            if (students.Count > 0)
            {
                Student olderStud = students[0];
                for (int i = 1; i < students.Count; i++)
                {
                    if (students[i].Age > olderStud.Age)
                        olderStud = students[i];
                }
                return olderStud;
            }
            else
                throw new Exception("Список студентов пуст");
        }
        public static Student YoungerStudent()
        {
            if (students.Count > 0)
            {
                Student youngerStud = students[0];
                for (int i = 1; i < students.Count; i++)
                {
                    if (students[i].Age < youngerStud.Age)
                        youngerStud = students[i];
                }
                return youngerStud;
            }
            else
                throw new Exception("Список студентов пуст");
        }
        public static int AvgAge()
        {
            if (students.Count>0)
            {
                int avgAge = students[0].Age;
                for (int i = 1; i < students.Count; i++)
                    avgAge += students[i].Age;
                return (int)avgAge / students.Count;
            }
            else
                throw new Exception("Список студентов пуст");
        }
        public static string PrintAllStudents()
        {
            if (students.Count > 0)
            {
                string list = students[0].Info() + "\n";
                for (int i = 1; i < students.Count; i++)
                    list += students[i].Info() + "\n";
                return list;
            }
            else
                throw new Exception("Список студентов пуст");
        }
    }
}
