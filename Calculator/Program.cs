namespace Calculator;

class Program
{
    static void Main(string[] args)
    {
        var calc1 = new Calculator(10, 5, '+');
        Console.WriteLine($"10 + 5 = {calc1.calculate()}");

        var calc2 = new Calculator(10, 5, '-');
        Console.WriteLine($"10 - 5 = {calc2.calculate()}");

        var calc3 = new Calculator(10, 5, '*');
        Console.WriteLine($"10 * 5 = {calc3.calculate()}");

        var calc4 = new Calculator(10, 5, '/');
        Console.WriteLine($"10 / 5 = {calc4.calculate()}");

        try
        {
            var calc5 = new Calculator(10, 0, '/');
            Console.WriteLine($"10 / 0 = {calc5.calculate()}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}