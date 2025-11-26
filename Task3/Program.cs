using System;

class Program
{
    static void Main(string[] args)
    {
        // Test Printer
        Printer printer = new Printer();
        printer.Print("Hello");
        printer.Print(123);
        printer.Print("Repeat", 3);

        // Test Teachers
        Teacher englishTeacher = new EnglishTeacher();
        Teacher nepaliTeacher = new NepaliTeacher();

        englishTeacher.Teaching();   // Teacher teaches in English
        nepaliTeacher.Teaching();    // Teacher teaches in Nepali

        englishTeacher.SalaryInfo(); // Salary info (fixed behavior)
    }
}