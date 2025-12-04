using System;
using System.Collections.Generic;

// Base class
class Person
{
    public string Name { get; set; }

    public Person(string name)
    {
        this.Name = name;
    }
}

// Derived class
class Student : Person
{
    public int RollNumber { get; set; }
    public char Grade { get; set; }

    public Student(string name, int rollNumber, char grade) : base(name)
    {
        this.RollNumber = rollNumber;
        this.Grade = grade;
    }
}

class Program
{
    // List to store all the students
    static List<Student> students = new List<Student>();

    public static void Main(string[] args)
    {
        // Console app menu
        while (true)
        {   Console.WriteLine("--------------------------------------------");
            Console.WriteLine("STUDENT MANAGEMENT SYSTEM");
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("1. ADD A NEW STUDENT");
            Console.WriteLine("2. DISPLAY ALL STUDENTS");
            Console.WriteLine("3. SEARCH STUDENT BY ROLL NUMBER");
            Console.WriteLine("4. UPDATE STUDENT'S GRADE");
            Console.WriteLine("5. EXIT");
            Console.WriteLine("Enter your choice (1-5):");

            string choice = Console.ReadLine();

            // Actions chosen from menu
            switch (choice)
            {
                case "1":
                    AddNewStudent();
                    break;
                case "2":
                    DisplayAll();
                    break;
                case "3":
                    SearchStudent();
                    break;
                case "4":
                    UpdateGrade();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("\nInvalid choice. Please try again.\n");
                    break;
            }
        }
    }

    // Add a new Student to the list
    public static void AddNewStudent()
    {
        try
        {   
            // User inputs the details
            Console.WriteLine("Enter Student Name:");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Roll Number:");
            int rollNumber = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Grade(A-F):");
            char grade = char.Parse(Console.ReadLine().ToUpper());

            // New Student is created and added to the list
            Student newStudent = new Student(name, rollNumber, grade);
            students.Add(newStudent);
            Console.WriteLine("\nNew student successfully added.");
        }

        // Catch invalit inputs
        catch (Exception ex)
        {
            Console.WriteLine("You have entered invalid data: " + ex.Message);
        }
        Console.WriteLine();
    }

    // Display all students in the list
    public static void DisplayAll()
    {
        Console.WriteLine("\nList of all students:\n");
        foreach (var student in students)
        {
            Console.WriteLine($"Name: {student.Name}, Roll Number: {student.RollNumber}, Grade: {student.Grade}");
        }
        Console.WriteLine();
    }

    // Find the student by their roll number
    public static void SearchStudent()
    {
        try
        {
            Console.WriteLine("Enter roll number to find the student:");
            Console.WriteLine();
            int rollNumber = int.Parse(Console.ReadLine());

            // Find sstudent whose roll number matches the input
            var student = students.Find(n => n.RollNumber == rollNumber);

            if (student == null)
            {
                Console.WriteLine("Student not found!");
                return;
            }
            else
            {
                Console.WriteLine($"Name: {student.Name}, Roll Number: {student.RollNumber}, Grade: {student.Grade}");
                Console.WriteLine();
            }
        }
        // Catch invalid inputs
        catch (Exception ex)
        {
            Console.WriteLine("You have entered invalid data: " + ex.Message);
        }
       
        
    }

    public static void UpdateGrade()
    {
        try
        {
            Console.WriteLine("Enter roll number to update the grade:");
            int rollNumber = int.Parse(Console.ReadLine());

            // Find student whose roll number matches the input
            var student = students.Find(n => n.RollNumber == rollNumber);

            if (student == null)
            {
                Console.WriteLine("Student not found!");
                return;
            }
            else
            {
                // Update the grade
                Console.WriteLine("Enter new Grade(A-F):");
                char newGrade = char.Parse(Console.ReadLine().ToUpper());
                student.Grade = newGrade;
                Console.WriteLine("\nStudent grade successfully updated.\n"); 
            }
            
        }
        // Catch invalid inputs
        catch (Exception ex)
        {
            Console.WriteLine("You have entered invalid data: " + ex.Message);
        }
    }
}
