 public class Employee
    {
   public String firstName { get; set; }
   public String lastName { get; set; }    
   public void printFullName()
    {
        Console.WriteLine($"Employee Name: {firstName} {lastName}");
    }

    

}
public class partTimeEmployee : Employee
{
    public int hoursWorked { get; set; }
    public double hourlyRate { get; set; }
    public double calculatePay()
    {
        return hoursWorked * hourlyRate;
    }
}
public class fullTimeEmployee : Employee
{
    public double annualSalary { get; set; }
    public double calculatePay()
    {
        return annualSalary / 12; // Monthly pay
    }
}
public class contractor : Employee
{
    public int hoursWorked { get; set; }
    public double hourlyRate { get; set; }
    public double calculatePay()
    {
        return hoursWorked * hourlyRate;
    }
}