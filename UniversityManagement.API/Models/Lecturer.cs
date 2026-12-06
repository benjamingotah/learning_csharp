namespace UniversityManagement.API.Models;

public class Lecturer : UniversityMember
{

    public string EmployeeId { get; private set; } = string.Empty;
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