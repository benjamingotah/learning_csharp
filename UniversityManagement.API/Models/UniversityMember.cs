namespace UniversityManagement.API.Models;

public abstract class UniversityMember
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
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