using System;

namespace method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Program program = new Program();
            program.Getcurrentyear();
        }
       
        public void Getcurrentyear()
        {
            DateTime currentyear = DateTime.Now;    
            int Currentyear = DateTime.Now.Year;
            Console.WriteLine("the current year is " + currentyear);
        }
    }
}