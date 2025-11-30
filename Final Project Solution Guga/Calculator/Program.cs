namespace Calculator
{ 
    using System;

    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("Enter first number:");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Enter operator (+,-,*,/,%,0 to exit):");
                string operation = Console.ReadLine();

                if (operation == "0")
                {
                    Console.WriteLine("Exiting from calculator");
                    break;
                }
                else if (operation != "+" && operation != "-" && operation != "*" && operation != "/" && operation != "%")
                {
                    Console.WriteLine("Invalid operator. Please try again.");
                    continue;
                }

                Console.WriteLine("Enter second number:");
                double num2 = Convert.ToDouble(Console.ReadLine());

                try
                {
                    double result = Calculator(num1, num2, operation);
                    Console.WriteLine($"Result: {result}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"Error:{ex.Message}");
                }
                Console.WriteLine();
            }
        }
        static double Calculator(double num1, double num2, string operation)
        {
            switch (operation)
            {
                case "+":
                    return num1 + num2;
                case "-":
                    return num1 - num2;
                case "*":
                    return num1 * num2;
                case "/":
                    if (num2 == 0)
                        throw new DivideByZeroException("Division By Zero Is Not Allowed.");
                    return num1 / num2;
                case "%":
                    return num1 % num2;
                default:
                    throw new ArgumentException("Invalid operator.");
            }
        }
    }
}

