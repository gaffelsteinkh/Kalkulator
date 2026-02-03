
using System.Globalization;
using System.Numerics;

public class UserInput
{
    static double StringToDouble(string str)
    {
        if (!double.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out double n))
        {
            throw new Exception("Failed to parse");
        }
        return n;
    }

    public static double UserInput1()
    {
        Console.WriteLine("Enter number one: ");
        string? input1 = Console.ReadLine();
        
        if(input1 == null)
        {
            throw new Exception("no input");
        }
        return StringToDouble(input1);
    }
    
    public static double UserInput2()
    {
        Console.WriteLine("Enter number two: ");
        string? input2 = Console.ReadLine();
        
        if(input2 == null)
        {
            throw new Exception("no input");
        }
        return StringToDouble(input2);
    }

}
