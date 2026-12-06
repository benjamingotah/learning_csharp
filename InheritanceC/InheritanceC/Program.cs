
Lecturer lecturer1 = new Lecturer();

lecturer1.Name = "Benjamin";
lecturer1.Age = 30;
lecturer1.Subject = "Software";
lecturer1.Introduce();
lecturer1.Teach();



public class Person
{
    public string Name { get; set; }

    public int Age { get; set; }

    public void Introduce()
    {
        Console.WriteLine($"My name is {Name} and I am {Age}");
    }
}


public class Lecturer: Person
{
    public string Subject { get; set; }

    public void Teach()
    {
        Console.WriteLine(Subject);
    }
}