public class ParseHelper
{
    public static double StringToDouble(string str)
    {
        if (!double.TryParse(str, out double n)) 
        {
            throw new Exception("Failed to parse");
        }
        return n;
    }
}
