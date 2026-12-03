//1
//string[] colors = new string[4];
//colors[0] = "Red";
//colors[1] = "Green";
//colors[2] = "Blue";
//Console.WriteLine (colors[2]);
//2
//string[] colors = new[] { "Red", "Green", "Blue"  };
//Console.WriteLine (colors[0]);
//3
//string[] colors = { "Red", "Green", "Blue" };
//Console.WriteLine (colors[1]);

Console.WriteLine("start of program");
    Console.WriteLine("please enter the number of elements in the array");
string? input = Console.ReadLine();
if (!int.TryParse(input, out int number))
{
    Console.WriteLine("Invalid input; expected an integer.");
    return;
}

if (number > 0)
{
        Console.WriteLine("the number is postive ");
    }
else if (number < 0)
{
        Console.WriteLine("the number isnot positve");
    }
else
{
    Console.WriteLine("equle zero");
}
Console.WriteLine("project is completed");