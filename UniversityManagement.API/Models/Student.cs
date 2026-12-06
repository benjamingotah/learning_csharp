namespace UniversityManagement.API.Models;

public class Student : UniversityMember
{

    public string StudentId { get; private set; } = string.Empty;
    public double GPA { get; private set; }

    public Student(string name, int age, string studentId, double gPA) : base(name, age)
    {
        if (string.IsNullOrWhiteSpace(studentId))
        {
            throw new ArgumentException("StudentID cannot be empty.");
        }

        if (gPA < 0 || gPA > 4)
        {
            throw new ArgumentException("GPA must between o and 4 inclusive");
        }

        StudentId = studentId;
        GPA = gPA;
    }



    public void UpdateGPA(double gPA)
    {
        if (gPA < 0 || gPA > 4)
        {
            throw new ArgumentOutOfRangeException("GPA must between o and 4 inclusive");
        }

        GPA = gPA;
    }

    public override void PerformRole()
    {
        Console.WriteLine("I am a Student");
    }
}