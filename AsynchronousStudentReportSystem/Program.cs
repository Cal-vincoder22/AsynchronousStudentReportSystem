using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AsynchronousStudentReportSystem
{
    class Student
    {
        public string Name { get; set; }
        public string StudentNumber { get; set; }
        public int Marks { get; set; }

        public Student(string name, string studentNumber, int marks)
        {
            Name = name;
            StudentNumber = studentNumber;
            Marks = marks;
        }
    }

    class Program
    {
        static List<Student> students = new List<Student>();

        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting Student Report System...");

            await LoadStudentData();
            await GenerateReport();

            Console.WriteLine("Student report completed.");
            Console.ReadLine();
        }

        static async Task LoadStudentData()
        {
            Console.WriteLine("Loading student data...");
            await Task.Delay(2000);

            students.Add(new Student("Lefa", "ST001", 78));
            students.Add(new Student("Thabo", "ST002", 65));
            students.Add(new Student("Mpho", "ST003", 82));
            students.Add(new Student("Naledi", "ST004", 91));
            students.Add(new Student("Sipho", "ST005", 54));

            Console.WriteLine("Student data loaded successfully.");
        }

        static async Task GenerateReport()
        {
            Console.WriteLine("Generating student report...");
            await Task.Delay(3000);
            Console.WriteLine("Report generated successfully.");

            foreach (var student in students)
            {
                Console.WriteLine();
                Console.WriteLine($"Student: {student.Name}");
                Console.WriteLine($"Student Number: {student.StudentNumber}");
                Console.WriteLine($"Marks: {student.Marks}");
            }
        }
    }
}
