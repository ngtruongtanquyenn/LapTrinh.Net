using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lap_01
{
    // Lop co so
    class Person
    {
        private string fullName;
        private int birthYear;
        private string degree;

        public string FullName { get => fullName; set => fullName = value; }
        public int BirthYear { get => birthYear; set => birthYear = value; }
        public string Degree { get => degree; set => degree = value; }
        public Person()
        {
            FullName = "Nguyen Van A";
            BirthYear = 2000;
            Degree = "Dai Hoc";
        }

        public Person(string fullName, int birthYear , string degree)
        {
            FullName = fullName;
            BirthYear = birthYear;
            Degree = degree;
        }

        public virtual void Display()
        {
            Console.WriteLine($"Ho ten : { FullName}");
            Console.WriteLine($"Nam Sinh : {BirthYear}");
            Console.WriteLine($"Bang cap : {Degree}");
        }

    }

    // Lop Student ke thua Person

    class Student : Person
    {
        private int studentID;
        private string faculty;
        private float mark;

        public int StudentID { get => studentID; set => studentID = value; }
        public string Faculty { get => faculty; set => faculty = value; }
        public float Mark { get => mark; set => mark = value; }

        public Student() : base ()
        {
            StudentID = 1;
            Faculty = "A";
            Mark = 0;
        }

        public Student(int id, string fullName, int birthYear , string degree, 
            string faculty , float mark)
        :base(fullName, birthYear, degree)
        {
            studentID = id;
            Faculty = faculty;
            Mark = mark;    
        }

        public override void Display()
        {
            Console.WriteLine("=================================");
            Console.WriteLine($"MSSV: {StudentID}");
            base.Display();
            Console.WriteLine($"Khoa: {Faculty}");
            Console.WriteLine($"Điểm TB: {Mark}");
            Console.WriteLine("=================================");
        }

        public override string ToString()
        {
            return $"MSSV: {StudentID} - {FullName} - {Faculty} - {Mark}";
        }

        public void InputData()
        {
            Console.Write("  Mã số sinh viên: ");
            StudentID = int.Parse(Console.ReadLine());

            Console.Write("  Họ tên: ");
            FullName = Console.ReadLine();

            Console.Write("  Năm sinh: ");
            BirthYear = int.Parse(Console.ReadLine());

            Console.Write("  Bằng cấp: ");
            Degree = Console.ReadLine();

            Console.Write("  Khoa: ");
            Faculty = Console.ReadLine();

            Console.Write("  Điểm trung bình: ");
            Mark = float.Parse(Console.ReadLine());
        }
    }
    class Tester
    {
        // Phuong thuc nhap mot sinh vien
        private static Student InputOneStudent(int index)
        {
            Console.WriteLine($"Nhap thong tin sinh vien thu {index + 1}");
            Student st = new Student();
            st.InputData();
            return st;
        }

        // Phương thức nhập danh sách sinh viên
        private static ArrayList InputStudentList(int n)
        {
            ArrayList students = new ArrayList();
            for (int i = 0; i < n; i++)
            {
                students.Add(Tester.InputOneStudent(i));
            }
            return students;
        }

        // Phương thức xuất danh sách sinh viên
        private static void DisplayStudentList(ArrayList students)
        {
            Console.WriteLine("\n\n====== DANH SÁCH SINH VIÊN ======");
            int i = 1;
            foreach (Student student in students)
            {
                Console.WriteLine($"\n--- Sinh viên thứ {i++} ---");
                student.Display();
            }

        }

        // CalculateAverageMark of all students
        private static float CalculateAverageMark(ArrayList students)
        {
            if (students == null || students.Count == 0)
                return 0;

            float sum = 0;
            foreach (Student student in students)
            {
                sum += student.Mark;
            }

            return sum / students.Count;
        }

        // Find Student by name (student / null)
        private static Student FindStudentByName(ArrayList students, string name)
        {
            foreach (Student student in students)
            {
                if (student.FullName.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return student;
                }
            }
            return null;
        }

        /*
        public static void Main(string[] args)
        {
            int n;
            Console.Write("Nhap vao so luong SV:");
            n = int.Parse(Console.ReadLine());

            // Gọi phương thức
            var DSSV = InputStudentList(n);
            DisplayStudentList(DSSV);

            //Tinh diem trung binh tat ca sv
            float avg = CalculateAverageMark(DSSV);
            Console.WriteLine($"\n👉 Điểm trung bình của tất cả sinh viên: {avg}");

            //Tim sinh vien theo ten
            Console.Write("\nNhap ten sinh vien can tim: ");
            string name = Console.ReadLine();

            Student found = FindStudentByName(DSSV, name);

            if (found != null)
            {
                Console.WriteLine("\n Tim thay sinh vien:");
                found.Display();
            }
            else
            {
                Console.WriteLine("\n Khong tim thay sinh vien!");
            }

            Console.ReadLine();
        */
        }
    }