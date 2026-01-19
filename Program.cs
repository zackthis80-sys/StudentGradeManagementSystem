using System;
using System.Collections.Generic;
using System.Linq;

namespace ScholarTrack
{
    class Program
    {
        // Simple data structure to hold student info
        class Student
        {
            public string ID { get; set; }
            public string Name { get; set; }
            public List<double> Grades { get; set; } = new List<double>();
        }

        static List<Student> students = new List<Student>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- ScholarTrack: Student Grade Manager ---");
                Console.WriteLine("1. Add New Student");
                Console.WriteLine("2. Add Grade to Student");
                Console.WriteLine("3. Display All Records");
                Console.WriteLine("4. Exit");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudent();
                        break;
                    case "2":
                        AddGrade();
                        break;
                    case "3":
                        DisplayRecords();
                        break;
                    case "4":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        // METHOD: Add a new student
        static void AddStudent()
        {
            Console.Write("Enter Student ID: ");
            string id = Console.ReadLine();
            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine();

            students.Add(new Student { ID = id, Name = name });
            Console.WriteLine("Student added successfully!");
        }

        // METHOD: Add a grade to an existing student
        static void AddGrade()
        {
            Console.Write("Enter Student ID to add grade: ");
            string id = Console.ReadLine();
            var student = students.Find(s => s.ID == id);

            if (student != null)
            {
                Console.Write("Enter Grade (0-100): ");
                if (double.TryParse(Console.ReadLine(), out double grade))
                {
                    // VALIDATION: Control structure
                    if (grade >= 0 && grade <= 100)
                    {
                        student.Grades.Add(grade);
                        Console.WriteLine("Grade added!");
                    }
                    else
                    {
                        Console.WriteLine("Error: Grade must be between 0 and 100.");
                    }
                }
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }

        // METHOD: Calculate average with a return type
        static double CalculateAverage(List<double> grades)
        {
            if (grades.Count == 0) return 0;
            double sum = 0;
            // LOOP: Iterating through grades
            foreach (var g in grades)
            {
                sum += g;
            }
            return sum / grades.Count;
        }

        // METHOD: Displaying the data
        static void DisplayRecords()
        {
            Console.WriteLine("\n--- Student Records ---");
            foreach (var s in students)
            {
                double avg = CalculateAverage(s.Grades);
                Console.WriteLine($"ID: {s.ID} | Name: {s.Name} | Avg: {avg:F2}");
            }
        }
    }
}