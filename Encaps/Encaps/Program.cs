

//Student student = new Student("Benjamin", 85);
//student.SetScore(95);

//Console.WriteLine(student.Name);
//Console.WriteLine(student.Score);




//public class Student
//{
//    public string Name { get; set; }

//    public int Score { get; private set; }

//    public Student(string name, int score)
//    {
//        Name = name;
//        Score = score;
//    }

//    public void SetScore(int score)
//    {
//        if(score < 0 || score > 100)
//        {
//            throw new ArgumentException("Enter a number between 0 and 100");
//        }

//        Score = score;
//    }
//}


Employee emp1 = new Employee("Benjamin", 400m);

Console.WriteLine(emp1.Name);
Console.WriteLine(emp1.Salary);

emp1.IncreaseSalary(500m);
Console.WriteLine(emp1.Salary);



public class Employee
{
    public string Name { get; set; }

    public decimal Salary { get; private set; }

    public Employee(string name, decimal salary)
    {
        if (salary < 0)
        {
            throw new ArgumentException("Salary cannot be less than zero");
        }

        Name = name;
        Salary = salary;
    }

    public void IncreaseSalary(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount cannot be zero or less than zero");
        }

        Salary += amount;
    }
}





