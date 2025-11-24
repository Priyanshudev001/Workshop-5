using System;

class Program
{
    static void Main(string[] args)
    {

        // Compile-time Polymorphism: Method Overloading

        Printer printer = new Printer();

        printer.Print("Hello Polymorphism!");
        printer.Print(25);
        printer.Print("Repeated message", 3);

        Console.WriteLine("\n-----------------------------------\n");


        // Runtime Polymorphism: Method Overriding


        // Nepali Teacher object
        NepaliTeacher nepaliTeacher = new NepaliTeacher();
        nepaliTeacher.Name = "Pratyush";
        Console.WriteLine("Teacher Name: " + nepaliTeacher.Name);
        nepaliTeacher.Teaching();     // overridden
        nepaliTeacher.SalaryInfo();

        Console.WriteLine();

        // English Teacher object
        EnglishTeacher englishTeacher = new EnglishTeacher();
        englishTeacher.Name = "Ratyush";
        Console.WriteLine("Teacher Name: " + englishTeacher.Name);
        englishTeacher.Teaching();     // inherited (not overridden)
        englishTeacher.SalaryInfo();

        Console.ReadLine();
    }
}