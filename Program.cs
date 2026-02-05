public class Program
{


    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to this basic Calculator!");
        double sum = 0;
        while (true)
        {
            Thread.Sleep(1500);
            Console.WriteLine("Choose operator: [ +, -, /, *, Clear, Exit]");
            string? OP = Console.ReadLine();

            if (OP?.ToLower() == "exit")
                {
                    return;
                }
            if (OP?.ToLower() == "clear")
            {
                sum = 0;
                Console.WriteLine("Sum has been cleared\n");
                continue;
            }
            string[] validOP = {"+", "-", "*", "/", "clear", "Clear"};
            if (!validOP.Contains(OP))
                {
                    Console.WriteLine("Operator ERROR");
                    continue;
                }
            
            
            Console.WriteLine("Input first number:");
            double parsedNum1 = ParseHelper.StringToDouble(Console.ReadLine()!);

            Console.WriteLine("Input the second number:");
            double parsedNum2 = ParseHelper.StringToDouble(Console.ReadLine()!);

            double result = OP switch
            {
                "+" => Calculator.AddNumbers(parsedNum1, parsedNum2),
                "-" => Calculator.SubNumbers(parsedNum1, parsedNum2),
                "*" => Calculator.MultiNumbers(parsedNum1, parsedNum2),
                "/" => Calculator.DivNumbers(parsedNum1, parsedNum2),
                _ => throw new InvalidOperationException("Unknown operation ERROR")
            };
            Console.WriteLine($"{parsedNum1} {OP} {parsedNum2} = {result}");
            sum += result;
            Console.WriteLine($"The total sum is: {sum}");

        }
    }
}

