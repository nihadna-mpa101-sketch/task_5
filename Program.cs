using System;

namespace StudentManagement
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int[] Grades = new int[0];

        public double GetAverage()
        {
            if (Grades.Length == 0)
                return 0;

            int sum = 0;
            foreach (var grade in Grades)
                sum += grade;

            return (double)sum / Grades.Length;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"ID: {Id} | Ad: {Name} | Soyad: {Surname} | Orta bal: {GetAverage():0.00}");
        }
    }

    class Program
    {
        static void Main()
        {
            Student[] students = new Student[0];
            bool Running = true;

            while (Running)
            {
                Console.WriteLine("1. telebe elave et");
                Console.WriteLine("2. Qiymeti daxil et");
                Console.WriteLine("3. Telebe siyahisi");
                Console.WriteLine("4. Cixis");
                Console.Write("Daxil edin(1-4): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddNewStudent(ref students);
                        break;

                    case "2":
                        AddGradeToStudent(ref students);
                        break;

                    case "3":
                        ShowAllStudents(students);
                        break;

                    case "4":
                        Running = false;
                        Console.WriteLine("Cixish");
                        break;

                    default:
                        Console.WriteLine("Yeniden cehd edin");
                        break;
                }
            }
        }

        static void AddNewStudent(ref Student[] students)
        {
            Console.Write("\nId: ");
            int id = Convert.ToInt32(Console.ReadLine());

            foreach (var st in students)
            {
                if (st.Id == id)
                {
                    Console.WriteLine("bu Id artiq var");
                    return;
                }
            }

            Console.Write("telebe adini daxil et: \n telebe soyadini daxil et: ");
            string name = Console.ReadLine();
            string surname = Console.ReadLine();
            

            Student newStudent = new Student
            {
                Id = id,
                Name = name,
                Surname = surname
            };

            Array.Resize(ref students, students.Length + 1);
            students[students.Length - 1] = newStudent;

            Console.WriteLine($"Telebe {name} {surname}");
        }

        static void AddGradeToStudent(ref Student[] students)
        {
            if (students.Length == 0)
            {
                Console.WriteLine("elave olunmadi");
                return;
            }

            Console.Write("qiymetlendirilecek telebenin Id daxil et ");
            int searchId = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < students.Length; i++)
            {
                if (students[i].Id == searchId)
                {
                    Console.Write($"yeni qiymet(0-100) {students[i].Name} ucun: ");
                    int newGrade = Convert.ToInt32(Console.ReadLine());

                    if (newGrade < 0 || newGrade > 100)
                    {
                        Console.WriteLine("Qiymet 0 ile 100 arasinda olmalidir!");
                        return;
                    }

                    Array.Resize(ref students[i].Grades, students[i].Grades.Length + 1);
                    students[i].Grades[students[i].Grades.Length - 1] = newGrade;

                    Console.WriteLine($"Qiymet {newGrade}");
                    return;
                }
            }

            Console.WriteLine("telebe tapilmadi");
        }

        static void ShowAllStudents(Student[] students)
        {
            Console.WriteLine("\nButun telebeler:");
            foreach (var student in students)
                student.ShowInfo();
        }
    }
}
