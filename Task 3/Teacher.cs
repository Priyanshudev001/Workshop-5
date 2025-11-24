public class Teacher
{
    public string Name { get; set; }

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // This method cannot be overridden because we did NOT make it virtual.
    public void SalaryInfo()
    {
        Console.WriteLine($"{Name}'s salary is processed by the school.");
    }
}
