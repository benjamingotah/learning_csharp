Shape rect1 = new Rectangle();
rect1.Display();
rect1.CalculateArea(4, 6);


public abstract class Shape
{
    public abstract void CalculateArea(double x, double y);

    public void Display()
    {
        Console.WriteLine("Calculating shape area...");
    }
}


public class Rectangle: Shape
{
    public override void CalculateArea(double x, double y)
    {
        double area = x * y;
        Console.WriteLine("The area is " + area);
    }
}