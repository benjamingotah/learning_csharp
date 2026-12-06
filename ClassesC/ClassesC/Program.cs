Console.WriteLine("Hello, World!");

Person p1 = new("Benjamin", "Gotah", 45);
Console.WriteLine(p1.Fullname.ToUpper());
p1.Introduce();
public class Person(string firstName, string lastName, int age)
{
    public string Firstname { get; } = firstName;
    public string Lastname { get; } = lastName;

    public int Age { get; } = age;


    public string Fullname => $"{Firstname} {Lastname}";

    //introduce the person

    public void Introduce() =>
        Console.WriteLine($"Hi, I am {Fullname}. I am {Age}years old.");

};
