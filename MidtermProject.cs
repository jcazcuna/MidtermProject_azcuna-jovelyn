using System;
using System.IO;

public class Student
{
    public string? FirstName { get; set; }
    public string? MiddleInitial { get; set; }
    public string? LastName { get; set; }
    public string? Birthdate { get; set; }
    public int Age { get; set; }
    public string? Address { get; set; }
    public string? ContactNumber { get; set; }
    public string? Course { get; set; }
    public string? YearLevel { get; set; }
}

public class Subject
{
    public string? StudentLastName { get; set; }
    public string? SubjectName { get; set; }
    public string? SubjectID { get; set; }
}

public class Grade
{
    public string? StudentLastName { get; set; }
    public string? SubjectName { get; set; }
    public int Value { get; set; }
}

class Program
{
    static string studentPath = "students.txt";
    static string subjectPath = "subjects.txt";
    static string gradePath = "grades.txt";

    static void Main()
    {
        int option;

        do
        {
            Console.WriteLine("\n===== STUDENT MANAGEMENT MENU =====");
            Console.WriteLine("1. Add New Student");
            Console.WriteLine("2. Enroll Subjects");
            Console.WriteLine("3. Input Grades");
            Console.WriteLine("4. Display Grades");
            Console.WriteLine("5. Exit Program");
            Console.Write("Select option: ");

            option = Convert.ToInt32(Console.ReadLine());

            switch (option)
            {
                case 1:
                    AddStudent();
                    break;

                case 2:
                    AddSubject();
                    break;

                case 3:
                    InputGrade();
                    break;

                case 4:
                    DisplayGrades();
                    break;
            }

        } while (option != 5);
    }

    static void AddStudent()
    {
        Student student = new Student();

        Console.Write("First Name: ");
        student.FirstName = Console.ReadLine();

        Console.Write("Middle Initial: ");
        student.MiddleInitial = Console.ReadLine();

        Console.Write("Last Name: ");
        student.LastName = Console.ReadLine();

        Console.Write("Birthdate: ");
        student.Birthdate = Console.ReadLine();

        Console.Write("Age: ");
        student.Age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Address: ");
        student.Address = Console.ReadLine();

        Console.Write("Contact Number: ");
        student.ContactNumber = Console.ReadLine();

        Console.Write("Course: ");
        student.Course = Console.ReadLine();

        Console.Write("Year Level: ");
        student.YearLevel = Console.ReadLine();

        string record =
            student.FirstName + "," +
            student.MiddleInitial + "," +
            student.LastName + "," +
            student.Birthdate + "," +
            student.Age + "," +
            student.Address + "," +
            student.ContactNumber + "," +
            student.Course + "," +
            student.YearLevel;

        File.AppendAllText(studentPath, record + Environment.NewLine);

        Console.WriteLine("Student information saved successfully!");
    }

    static bool CheckStudent(string lastName)
    {
        if (!File.Exists(studentPath))
            return false;

        string[] students = File.ReadAllLines(studentPath);

        foreach (string line in students)
        {
            string[] data = line.Split(',');

            if (data[2].Equals(lastName, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    static void AddSubject()
    {
        Subject subject = new Subject();

        Console.Write("Enter Student Last Name: ");
        subject.StudentLastName = Console.ReadLine();

        if (!CheckStudent(subject.StudentLastName))
        {
            Console.WriteLine("Student record not found.");
            return;
        }

        Console.Write("Subject Name: ");
        subject.SubjectName = Console.ReadLine();

        Console.Write("Subject ID: ");
        subject.SubjectID = Console.ReadLine();

        string record =
            subject.StudentLastName + "," +
            subject.SubjectName + "," +
            subject.SubjectID;

        File.AppendAllText(subjectPath, record + Environment.NewLine);

        Console.WriteLine("Subject successfully added.");
    }

    static void InputGrade()
    {
        Grade grade = new Grade();

        Console.Write("Enter Student Last Name: ");
        grade.StudentLastName = Console.ReadLine();

        if (!CheckStudent(grade.StudentLastName))
        {
            Console.WriteLine("Student record not found.");
            return;
        }

        Console.Write("Subject Name: ");
        grade.SubjectName = Console.ReadLine();

        Console.Write("Grade: ");
        grade.Value = Convert.ToInt32(Console.ReadLine());

        string record =
            grade.StudentLastName + "," +
            grade.SubjectName + "," +
            grade.Value;

        File.AppendAllText(gradePath, record + Environment.NewLine);

        Console.WriteLine("Grade has been recorded.");
    }

    static void DisplayGrades()
    {
        Console.Write("Enter Student Last Name: ");
        string lastName = Console.ReadLine();

        if (!File.Exists(studentPath) || !File.Exists(gradePath))
        {
            Console.WriteLine("No records available.");
            return;
        }

        string[] students = File.ReadAllLines(studentPath);

        string firstName = "";
        string course = "";
        string year = "";

        foreach (string line in students)
        {
            string[] data = line.Split(',');

            if (data[2].Equals(lastName, StringComparison.OrdinalIgnoreCase))
            {
                firstName = data[0];
                course = data[7];
                year = data[8];
                break;
            }
        }

        Console.WriteLine("\n" + lastName + ", " + firstName + " - " + course + " " + year);

        string[] grades = File.ReadAllLines(gradePath);

        int count = 1;

        foreach (string line in grades)
        {
            string[] data = line.Split(',');

            if (data[0].Equals(lastName, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Sub " + count + " ----- " + data[2]);
                count++;
            }
        }
    }
}