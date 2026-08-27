using System;

public static class Program
{
    public static void Main()
    {
    Person john = new Person("John Doe", "5.695.917-4");
    Person jane = new Person("Jane Doe", "3.806.926-6");
    try
        {
            john.Name="";
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"validacion correcta {ex.Message}");
        }
    john.IntroduceYourself();
    jane.IntroduceYourself();
    }
    
}
