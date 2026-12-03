namespace methoed1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Program program = new Program();
            double area = program.calculateArea(5.0, 12.0);

            Console.WriteLine("The area of the rectangle is: " + area);
        }
        public Double calculateArea(double length, double width)
        {
            double area = length * width;
            return area;
        }
    }
            
    }
