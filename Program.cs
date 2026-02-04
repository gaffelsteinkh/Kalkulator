public static class Program
{


    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to this basic Calculator!");

        while (true)
        {
        Thread.Sleep(1500);
        Console.WriteLine("Choose operator: [ +, -, /, *, Exit]");
        string? OP = Console.ReadLine();

        if (OP?.ToLower() == "exit")
            {
                return;
            }
        
        
        
        if (OP == "+")
        {
            Console.WriteLine(Calculator.AddNumbers(UserInput.UserInput1(), UserInput.UserInput2()));
        }
        if (OP == "-")
        {
            Console.WriteLine(Calculator.SubNumbers(UserInput.UserInput1(), UserInput.UserInput2()));
        }
        if (OP == "/")
        {
            Console.WriteLine(Calculator.DivNumbers(UserInput.UserInput1(), UserInput.UserInput2()));
        }
        if (OP == "*")
        {
            Console.WriteLine(Calculator.MultiNumbers(UserInput.UserInput1(), UserInput.UserInput2()));
        }
            
        }
    }

}