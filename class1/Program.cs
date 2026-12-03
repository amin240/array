public class Customer
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; }
    public string Address { get; set; }
}

public class Program
{
    public static void Main()
    {
        var customer = new Customer { CustomerId = 1, CustomerName = "John", Address = "123 Main St" };
        int? age = 25; 
        string? email = null;

        // 1. TERNARY OPERATOR (?:)
       
        string status = customer.CustomerId > 0 ? "Active" : "Inactive";
        Console.WriteLine($"Ternary: {status}");

        // 2. NULLABLE (.HasValue)
     
        if (age.HasValue)
        {
            Console.WriteLine($"Age has value: {age.Value}");
        }

        // 3. PATTERN MATCHING (object is {})
      
        if (customer is not null)
        {
            Console.WriteLine($"Customer exists: {customer.CustomerName}");
        }

        // 4. NULL-COALESCING OPERATOR (??)
        
        string displayEmail = email ?? "No email provided";
        Console.WriteLine($"Email: {displayEmail}");

        // 5. NULL-COALESCING ASSIGNMENT (??=)
        email ??= "default@email.com";
        Console.WriteLine($"Email after assignment: {email}");

        // 6. .ToString() method
        string idString = customer.CustomerId.ToString();
        Console.WriteLine($"ID as string: {idString}");

        // 7. IF STATEMENT
        if (customer.CustomerId == 1 && customer.CustomerName == "John")
        {
            Console.WriteLine(" Customer is John with ID 1");
        }
        else if (customer.CustomerId == 2)
        {
            Console.WriteLine(" Customer ID is 2");
        }
        else
        {
            Console.WriteLine(" Other customer");
        }

        // 8. SWITCH STATEMENT (Classic)
        switch (customer.CustomerId)
        {
            case 1:
                Console.WriteLine("SWITCH: VIP Customer");
                break;
            case 2:
                Console.WriteLine("SWITCH: Regular Customer");
                break;
            default:
                Console.WriteLine("SWITCH: Unknown Customer");
                break;
        }

        // 9. SWITCH 
        string customerType = customer.CustomerId switch
        {
            1 => "VIP",
            2 => "Regular",
            _ => "Unknown"
        };
        Console.WriteLine($"SWITCH Expression: {customerType}");

        // COMBINED EXAMPLE - All together
        ProcessCustomer(customer, age, email);
    }

    public static void ProcessCustomer(Customer customer, int? age, string? email)
    {
  
        string message = customer is not null
            ? $"{customer.CustomerName} ({email ?? "No email"})"
            : "No customer data";

   
        string ageCategory = age switch
        {
            null => "Age unknown",
            < 18 => "Minor",
            >= 18 and < 65 => "Adult",
            >= 65 => "Senior"
        };

   
        if (customer.CustomerId > 0 && age.HasValue && age.Value >= 18)
        {
            Console.WriteLine($"Valid adult customer: {customer.CustomerName}");
        }

        Console.WriteLine($"Message: {message} | Age Category: {ageCategory}");
    }
}