using NUnit.Framework;

namespace Calculator;

[TestFixture]
public class CalculatorTests
{
    [Test]
    public void TestAdd()
    {
        var calc = new Calculator(5, 3, '+');
        Assert.That(calc.calculate(), Is.EqualTo(8));
    }

    [Test]
    public void TestSubtract()
    {
        var calc = new Calculator(10, 4, '-');
        Assert.That(calc.calculate(), Is.EqualTo(6));
    }

    [Test]
    public void TestMultiply()
    {
        var calc = new Calculator(6, 7, '*');
        Assert.That(calc.calculate(), Is.EqualTo(42));
    }

    [Test]
    public void TestDivide()
    {
        var calc = new Calculator(15, 3, '/');
        Assert.That(calc.calculate(), Is.EqualTo(5));
    }

    [Test]
    public void TestDivideByZero()
    {
        var calc = new Calculator(10, 0, '/');
        Assert.Throws<DivideByZeroException>(() => calc.calculate());
    }

    [Test]
    public void TestInvalidOperation()
    {
        var calc = new Calculator(10, 5, '%');
        Assert.Throws<InvalidOperationException>(() => calc.calculate());
    }

    [Test]
    public void TestAddNegative()
    {
        var calc = new Calculator(-5, -3, '+');
        Assert.That(calc.calculate(), Is.EqualTo(-8));
    }

    [Test]
    public void TestMultiplyByZero()
    {
        var calc = new Calculator(100, 0, '*');
        Assert.That(calc.calculate(), Is.EqualTo(0));
    }

    [Test]
    public void TestDivideDecimal()
    {
        var calc = new Calculator(7, 2, '/');
        Assert.That(calc.calculate(), Is.EqualTo(3.5));
    }

    [Test]
    public void TestSubtractNegative()
    {
        var calc = new Calculator(5, -3, '-');
        Assert.That(calc.calculate(), Is.EqualTo(8));
    }

    [Test]
    public void TestAddZero()
    {
        var calc = new Calculator(5, 0, '+');
        Assert.That(calc.calculate(), Is.EqualTo(5));
    }

    [Test]
    public void TestSubtractZero()
    {
        var calc = new Calculator(5, 0, '-');
        Assert.That(calc.calculate(), Is.EqualTo(5));
    }

    [Test]
    public void TestZeroDivide()
    {
        var calc = new Calculator(0, 5, '/');
        Assert.That(calc.calculate(), Is.EqualTo(0));
    }

    [Test]
    public void TestMultiplyNegative()
    {
        var calc = new Calculator(-5, 3, '*');
        Assert.That(calc.calculate(), Is.EqualTo(-15));
    }

    [Test]
    public void TestDivideNegative()
    {
        var calc = new Calculator(-10, 2, '/');
        Assert.That(calc.calculate(), Is.EqualTo(-5));
    }

    [Test]
    public void TestDivideByZeroMessage()
    {
        var calc = new Calculator(10, 0, '/');
        var ex = Assert.Throws<DivideByZeroException>(() => calc.calculate());
        Assert.That(ex!.Message, Is.EqualTo("Division by zero"));
    }

    [Test]
    public void TestInvalidOperationMessage()
    {
        var calc = new Calculator(10, 5, 'x');
        var ex = Assert.Throws<InvalidOperationException>(() => calc.calculate());
        Assert.That(ex!.Message, Is.EqualTo("Invalid operation"));
    }

    [Test]
    public void TestSubtractResultNegative()
    {
        var calc = new Calculator(3, 10, '-');
        Assert.That(calc.calculate(), Is.EqualTo(-7));
    }
}
