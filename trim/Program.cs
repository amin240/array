     string userinput = "   same text here   ";
    string trimmedInput = userinput.Trim();
    Console.WriteLine(trimmedInput);
     string userinput1= "$$ same text here $$";
   Console.WriteLine(userinput1.Trim('$'));]

string[] cities = { "new york", "los angeles", "chicago", "houston", "phoenix" };
string usertypedtext = "Yor";
foreach (string city in cities)
{
   
    if (city.Contains(usertypedtext, StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("city found: " + city);
        break;
    }   
}