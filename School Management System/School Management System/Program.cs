UniversityService university = new();
{
    new Student("Benjamin", 25, "ST001", 3.75);
    new Lecturer("John", 40, "LE001", 5000);
    new Administrator("Mary", 35, "AD001", "Registry");
    new Student("Peter", 22, "ST002", 3.50);
    new Lecturer("Sarah", 38, "LE002", 6000);

}

 

Student stud1 = new("Benjamin", 25, "ST001", 3.75);
Student stud2 = new("John", 75, "ST002", 3.95);
Student stud3 = new("Samuel", 56, "ST003", 3.85);
Student stud4 = new("Fafa", 45, "ST004", 3.05);
Lecturer lecturer1 = new("John", 40, "EMP001", 5000);
Lecturer lecturer2 = new("Mary", 35, "EMP001", 6000);


try
{
    List<UniversityMember> universityMembers = university.GetMembers(2, 2);
    Console.WriteLine(universityMembers);
    //university.AddMember(stud1);
    //university.AddMember(stud2);
    //university.AddMember(stud3);
    //university.AddMember(stud4);
    //university.AddMember(lecturer1);
    //Console.WriteLine(university.SearchMembersByName("a").Count());
    //Console.WriteLine(university.GetMemberCount<Student>());
    //university.UpdateStudentGPA("ST001", 3.95);

    //Console.WriteLine(stud1.GPA);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}


//Student student = new Student("Benjamin", 25, "ST001", 3.75);

//student.DisplayInformation();
//student.PerformRole();

//Console.WriteLine(student.GPA);

//student.UpdateGPA(3.90);
//Console.WriteLine(student.GPA);


//List<UniversityMember> members = new()
//{
//    new Student("Benjamin",25,"ST001",3.75),
//    new Lecturer("John",40,"LE001",5000),
//    new Administrator("Mary",40,"AD001", "Registry")
//};

//foreach (UniversityMember member in members)
//{

//    double totalGPA = 0;
//    int studentCount = 0;
//    if (member is Student student)
//    {
//        double GPA = student.GPA;
//        totalGPA += GPA;
//        studentCount++;

//    }

//    if (studentCount > 0)
//    {
//        double average = totalGPA / studentCount;
//        Console.WriteLine($"Your average is {average}");
//    }
//    else
//    {
//        Console.WriteLine("No student found");
//    }

//    var stud = members.OfType<Student>().FirstOrDefault(m => m.StudentId == "ST001");

//    if (stud != null)
//    {
//        stud.UpdateGPA(3.95);
//        Console.WriteLine($"Your updated GPA is{stud.GPA}.");
//    }
//    else
//    {
//        Console.WriteLine("No student found");
//    }


//    member.DisplayInformation();
//    member.PerformRole();

//    Console.WriteLine("-------------------");
//}


public abstract class UniversityMember
{
    public string Name { get; private set; }
    public int Age { get; private set; }

    public UniversityMember(string name, int age)
    {
        if (age <= 0)
        {
            throw new ArgumentOutOfRangeException("Age cannot be less than 0");
        }

        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("Name cannot be empty.");
        }

        Name = name;
        Age = age;
    }

    public void DisplayInformation()
    {
        Console.WriteLine($"Name of member is {Name} and the age is {Age}years.");
    }

    public abstract void PerformRole();

}


public class Student : UniversityMember
{

    public string StudentId { get; private set; }
    public double GPA { get; private set; }
    public CreateStudentDto Dto { get; }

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

    public Student(CreateStudentDto dto)
    {
        Dto = dto;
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
public class Lecturer : UniversityMember
{

    public string EmployeeId { get; private set; }
    public decimal Salary { get; private set; }
    public Lecturer(string name, int age, string employeeId, decimal salary) : base(name, age)
    {
        if (string.IsNullOrWhiteSpace(employeeId))
        {
            throw new ArgumentException("EmployeeID cannot be empty.");
        }

        if (salary < 0)
        {
            throw new ArgumentException("Salary must be above 0.");
        }
        EmployeeId = employeeId;
        Salary = salary;
    }


    public override void PerformRole()
    {
        Console.WriteLine("I am a Lecturer.");
    }
}




//Administrator
public class Administrator : UniversityMember
{

    public string EmployeeId { get; private set; }
    public string Department { get; private set; }
    public Administrator(string name, int age, string employeeId, string department) : base(name, age)
    {
        if (string.IsNullOrWhiteSpace(employeeId))
        {
            throw new ArgumentException("EmployeeID cannot be empty.");
        }
        if (string.IsNullOrWhiteSpace(department))
        {
            throw new ArgumentException("Department cannot be empty.");
        }

        EmployeeId = employeeId;
        Department = department;
    }


    public override void PerformRole()
    {
        Console.WriteLine("I manage university records.");
    }
}