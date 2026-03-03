using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lap_01
{
    // ===== LỚP CƠ SỞ =====
    abstract class Staff
    {
        public string FullName { get; set; }
        public int BirthYear { get; set; }
        public string Degree { get; set; }

        public abstract double CalculateSalary();

        public virtual void Input()
        {
            Console.Write("Ho ten: ");
            FullName = Console.ReadLine();

            Console.Write("Nam sinh: ");
            BirthYear = int.Parse(Console.ReadLine());

            Console.Write("Bang cap: ");
            Degree = Console.ReadLine();
        }

        public virtual void Display()
        {
            Console.WriteLine($"Ho ten: {FullName}");
            Console.WriteLine($"Nam sinh: {BirthYear}");
            Console.WriteLine($"Bang cap: {Degree}");
        }
    }

    // ===== NHÀ QUẢN LÝ =====
    class Manager : Staff
    {
        public string Position { get; set; }
        public int WorkingDays { get; set; }
        public double SalaryLevel { get; set; }

        public override double CalculateSalary()
        {
            return WorkingDays * SalaryLevel;
        }

        public override void Input()
        {
            base.Input();
            Console.Write("Chuc vu: ");
            Position = Console.ReadLine();

            Console.Write("So ngay cong: ");
            WorkingDays = int.Parse(Console.ReadLine());

            Console.Write("Bac luong: ");
            SalaryLevel = double.Parse(Console.ReadLine());
        }

        public override void Display()
        {
            Console.WriteLine("=== NHA QUAN LY ===");
            base.Display();
            Console.WriteLine($"Chuc vu: {Position}");
            Console.WriteLine($"Ngay cong: {WorkingDays}");
            Console.WriteLine($"Bac luong: {SalaryLevel}");
            Console.WriteLine($"Luong: {CalculateSalary()}");
        }
    }

    // ===== NHÀ KHOA HỌC =====
    class Scientist : Manager
    {
        public int PublishedPapers { get; set; }

        public override void Input()
        {
            base.Input();
            Console.Write("So bai bao da cong bo: ");
            PublishedPapers = int.Parse(Console.ReadLine());
        }

        public override void Display()
        {
            Console.WriteLine("=== NHA KHOA HOC ===");
            base.Display();
            Console.WriteLine($"So bai bao: {PublishedPapers}");
        }
    }

    // ===== NHÂN VIÊN PHÒNG THÍ NGHIỆM =====
    class LabStaff : Staff
    {
        public double MonthlySalary { get; set; }

        public override double CalculateSalary()
        {
            return MonthlySalary;
        }

        public override void Input()
        {
            base.Input();
            Console.Write("Luong khoan: ");
            MonthlySalary = double.Parse(Console.ReadLine());
        }

        public override void Display()
        {
            Console.WriteLine("=== NV PHONG THI NGHIEM ===");
            base.Display();
            Console.WriteLine($"Luong khoan: {MonthlySalary}");
        }
    }

    // ===== CHƯƠNG TRÌNH CHÍNH =====
    class Program
    {/*
        static void Main(string[] args)
        {
            List<Staff> staffList = new List<Staff>();
            int choice;

            do
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Them nha khoa hoc");
                Console.WriteLine("2. Them nha quan ly");
                Console.WriteLine("3. Them nhan vien phong thi nghiem");
                Console.WriteLine("4. Hien thi danh sach");
                Console.WriteLine("5. Tinh tong luong theo tung loai");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Scientist sc = new Scientist();
                        sc.Input();
                        staffList.Add(sc);
                        break;

                    case 2:
                        Manager mg = new Manager();
                        mg.Input();
                        staffList.Add(mg);
                        break;

                    case 3:
                        LabStaff lb = new LabStaff();
                        lb.Input();
                        staffList.Add(lb);
                        break;

                    case 4:
                        Console.WriteLine("\n===== DANH SACH NHAN SU =====");
                        foreach (Staff s in staffList)
                        {
                            s.Display();
                            Console.WriteLine("---------------------------");
                        }
                        break;

                    case 5:
                        double totalScientist = 0, totalManager = 0, totalLab = 0;

                        foreach (Staff s in staffList)
                        {
                            if (s is Scientist)
                                totalScientist += s.CalculateSalary();
                            else if (s is Manager)
                                totalManager += s.CalculateSalary();
                            else if (s is LabStaff)
                                totalLab += s.CalculateSalary();
                        }

                        Console.WriteLine($"Tong luong nha khoa hoc: {totalScientist}");
                        Console.WriteLine($"Tong luong nha quan ly: {totalManager}");
                        Console.WriteLine($"Tong luong NV phong thi nghiem: {totalLab}");
                        break;
                }

            } while (choice != 0);

            Console.ReadLine();
        */
        }
    }
