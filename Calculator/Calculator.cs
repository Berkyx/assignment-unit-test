namespace Calculator;

public class Calculator
{
    private readonly double a;
    private readonly double b;
    private readonly char op;

    public Calculator(double a, double b, char op)
    {
        this.a = a;
        this.b = b;
        this.op = op;
    }

    public double calculate()
    {
        switch (op)
        {
            case '+':
                return a + b;
            case '-':
                return a - b;
            case '*':
                return a * b;
            case '/':
                if (b == 0)
                    throw new DivideByZeroException("Division by zero");
                return a / b;
            default:
                throw new InvalidOperationException("Invalid operation");
        }
    }
}