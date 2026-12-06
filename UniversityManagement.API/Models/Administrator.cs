namespace UniversityManagement.API.Models;

public class Administrator : UniversityMember
{

    public string EmployeeId { get; private set; } = string.Empty;
    public string Department { get; private set; } = string.Empty;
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