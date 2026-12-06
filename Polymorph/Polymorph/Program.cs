Shape shape1 = new Rectangle();
Shape shape2 = new Rectangle();
Shape shape3 = new Circle();
Shape shape4 = new Circle();

//shape1.CalculateArea(3, 4);
//shape2.CalculateArea(3, 4);

List<Shape> shapes = [shape1, shape2, shape3, shape4];

foreach (Shape shape in shapes)
{
    shape.CalculateArea(3, 3);
}
public class Shape
{
    public virtual void CalculateArea(double x, double y)
    {
        Console.WriteLine("Hey man");
    }
}


public class Rectangle: Shape
{
    public override void CalculateArea(double x, double y)
    {
        Console.WriteLine(x * y);
    }
}
public class Circle: Shape
{
    public override void CalculateArea(double x, double y)
    {
        Console.WriteLine(3.14*x * x);
    }
}


