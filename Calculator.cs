

public static class Calculator
{



    public static double AddNumbers(double a, double b)
    {
        return a + b;
    }
    public static double SubNumbers(double a, double b)
    {
        return a - b;
    }
    public static double MultiNumbers(double a, double b)
    {
        return a * b;
    }
    public static double DivNumbers(double a, double b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Bork");
        }
        else
        {
            return a / b;
        }
    
    }
}