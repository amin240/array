circle circle1 = new circle(5);
double result= circle1.calculateArea ();
Console.WriteLine ($"THE aree of circl with redius 5 is {result}");
circle1.print();


public abstract class shap
{
    public abstract double calculateArea();

    public void print ()
    {
        Console.WriteLine($"Area: {calculateArea()}");
    }
}
 public class circle : shap
{
    public double radius { get; set; }
    public circle(double radius)
    {
        this.radius = radius;
    }
    public override double calculateArea()
    {
        return Math.PI * radius * radius;
        throw new NotImplementedException();
    }
}