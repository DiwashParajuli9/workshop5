public class Teacher
{
    public string Name { get; set; }

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // Make SalaryInfo non-overridable: simply not virtual
    public void SalaryInfo()
    {
        Console.WriteLine("Salary info (fixed behavior)"); 
    }
}

public class NepaliTeacher : Teacher
{
    public override void Teaching()
    {
        Console.WriteLine("Teacher teaches in Nepali");
    }
}

public class EnglishTeacher : Teacher
{
    // No override for Teaching() — default base behavior
}