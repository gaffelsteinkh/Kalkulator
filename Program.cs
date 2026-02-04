public class Program
{


    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to this basic Calculator!");

        while (true)
        {
            try
            {
                
            Thread.Sleep(1500);
            Console.WriteLine("Choose operator: [ +, -, /, *, Exit]");
            string? OP = Console.ReadLine();

            if (OP?.ToLower() == "exit")
                {
                    return;
                }
            

            Console.WriteLine("Input first number:");
            double parsedNum1 = ParseHelper.StringToDouble(Console.ReadLine()!);

            Console.WriteLine("Input the second number:");
            double parsedNum2 = ParseHelper.StringToDouble(Console.ReadLine()!);

            
            if (OP == "+")
            {
                Console.WriteLine(Calculator.AddNumbers(parsedNum1, parsedNum2));
            }
            if (OP == "-")
            {
                Console.WriteLine(Calculator.SubNumbers(parsedNum1, parsedNum2));
            }
            if (OP == "/")
            {
                Console.WriteLine(Calculator.DivNumbers(parsedNum1, parsedNum2));
            }
            if (OP == "*")
            {
                Console.WriteLine(Calculator.MultiNumbers(parsedNum1, parsedNum2));
            }
                
            }
            catch (Exception)
            {
                Console.WriteLine("Unknown ERROR");
            }
        }
    }

}