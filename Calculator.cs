

public class Calculator
{

    

    public double AddNumbers(double a, double b)
    {
        return a + b;
    }
    public double SubNumbers(double a, double b)
    {
        return a - b;
    }
    public double MultiNumbers(double a, double b)
    {
        return a * b;
    }
    public double DivNumbers(double a, double b)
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