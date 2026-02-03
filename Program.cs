public static class Program
{


    static void Main(string[] args)
    {
        while (true)
        {
            
        Calculator calculator = new Calculator();
        UserInput inn = new UserInput();
        Console.WriteLine("Choose operator: [ +, -, /, *, Exit]");
        string? OP = Console.ReadLine();
        if (OP == "Exit")
            {
                return;
            }
        if (OP == "+")
        {
            Console.WriteLine(calculator.AddNumbers(UserInput.UserInput1(), UserInput.UserInput2()));
        }
        if (OP == "-")
        {
            Console.WriteLine(calculator.SubNumbers(UserInput.UserInput1(), UserInput.UserInput2()));
        }
        if (OP == "/")
        {
            Console.WriteLine(calculator.DivNumbers(UserInput.UserInput1(), UserInput.UserInput2()));
        }
        if (OP == "*")
        {
            Console.WriteLine(calculator.MultiNumbers(UserInput.UserInput1(), UserInput.UserInput2()));
        }
        }
    }

}