public class Circle
{
    // Constant variable inside class
    public const double PI = 3.14;
    
    // Method to calculate area
    public double CalculateArea(double radius)
    {
        return PI * radius * radius;
    }
    
    // Method to calculate perimeter
    public double CalculatePerimeter(double radius)
    {
        return 2 * PI * radius;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("TASK 2: Constants");
        
        // Create Circle object
        Circle circle = new Circle();
        
        
        double radius = 5.0;
        
        // Use class methods
        double area = circle.CalculateArea(radius);
        double perimeter = circle.CalculatePerimeter(radius);
        
        Console.WriteLine($"Circle with radius {radius}:");
        Console.WriteLine($"Area: {area}");
        Console.WriteLine($"Perimeter: {perimeter}");
        
   
   
    }
}