Console.WriteLine("Simple Calculator");

Console.Write("First number: ");
if (!double.TryParse(Console.ReadLine(), out double firstNumber))
{
    Console.WriteLine("Please enter a valid number.");
    return;
}

Console.Write("Operator (+, -, *, /): ");
string? operation = Console.ReadLine();

Console.Write("Second number: ");
if (!double.TryParse(Console.ReadLine(), out double secondNumber))
{
    Console.WriteLine("Please enter a valid number.");
    return;
}

if (operation == "/" && secondNumber == 0)
{
    Console.WriteLine("Cannot divide by zero.");
    return;
}

double result;
switch (operation)
{
    case "+":
        result = firstNumber + secondNumber;
        break;
    case "-":
        result = firstNumber - secondNumber;
        break;
    case "*":
        result = firstNumber * secondNumber;
        break;
    case "/":
        result = firstNumber / secondNumber;
        break;
    default:
        Console.WriteLine("Please enter one of: +, -, *, /.");
        return;
}

Console.WriteLine($"Result: {result}");
