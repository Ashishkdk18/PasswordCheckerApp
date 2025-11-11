using System;

class NumberConversion
{
    public void ConvertToInteger()
    {
        try
        {
            Console.Write("Enter a number: ");
            string input = Console.ReadLine();
            int number = Convert.ToInt32(input);
            Console.WriteLine($"You entered: {number}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid number format");
        }
        finally
        {
            Console.WriteLine("Program Executed");
        }
    }
}

class PasswordCheck
{
    public void ValidatePassword()
    {
        try
        {
            Console.Write("\nEnter your password: ");
            string password = Console.ReadLine();

            if (password.Length < 6)
            {
                throw new Exception("Password must be at least 6 characters.");
            }

            Console.WriteLine("Password satisfied the requirement");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create objects for each class and run their methods
        NumberConversion nc = new NumberConversion();
        nc.ConvertToInteger();

        PasswordCheck pc = new PasswordCheck();
        pc.ValidatePassword();
    }
}
