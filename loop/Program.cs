//for (int number = 2; number <= 10; number++)
//{
//    Console.WriteLine(number);
//}

  //string[] dayesofweek = { "sunday", "monday", "tuesday", "wednesday", "thursday", "friday", "saturday" };
  //Console.WriteLine("enter aday of the week");
  //string? input = Console.ReadLine();
  //foreach (var day in dayesofweek)

  //{ if (day.Equals(input, StringComparison.OrdinalIgnoreCase))
    //  {
      //    continue;
      //}
//          Console.WriteLine(day);


  //}
 // Console.WriteLine("loop ended");    

 // string userString="";
// int numberofcharacters = userString .Length;    
//  if (numberofcharacters > 20)
///{
//      Console.WriteLine("your masssage cannot be more than 20 characters");
//}
// else
// {
//   Console.WriteLine("the string is empty");
// }


String originalString = "programing is fun with c#";
     string SUBstringex=originalString.Substring(3);
string SUBstringex1= originalString.Substring(3,5);
   Console.WriteLine(SUBstringex1);
 int index = originalString.IndexOf("n");
   Console.WriteLine(index);
 int index = originalString.LastIndexOf("n");
 Console.WriteLine(index);
        Console.WriteLine(originalString.ToUpper());
    Console.WriteLine(originalString.ToLower());
     string replacedString = originalString.Replace("c#", "python");
    Console.WriteLine(originalString);
     Console.WriteLine(replacedString);
