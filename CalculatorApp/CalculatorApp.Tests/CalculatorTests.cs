namespace CalculatorApp.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_Positive_Numbers_ReturnsCorrectSum()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int a = 3, b = 2;

        // Act
        int result = calculator.Add(a, b);

        // Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public void Add_Negative_Numbers_ReturnsCorrectSum()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int a = -3, b = -2;

        // Act
        int result = calculator.Add(a, b);

        // Assert
        Assert.Equal(-5, result);
    }

    [Fact]
    public void Add_Zero_ReturnsSameNumber()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int a = 7, b = 0;

        // Act
        int result = calculator.Add(a, b);

        // Assert
        Assert.Equal(7, result);
    }

    [Fact]
    public void Subtract_Positive_Numbers_ReturnsCorrectDifference()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int a = 10, b = 4;

        // Act
        int result = calculator.Subtract(a, b);

        // Assert
        Assert.Equal(6, result);
    }

    [Fact]
    public void Subtract_Negative_Result()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int a = 3, b = 8;

        // Act
        int result = calculator.Subtract(a, b);

        // Assert
        Assert.Equal(-5, result);
    }

    [Fact]
    public void Multiply_Positive_Numbers_ReturnsCorrectProduct()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int a = 4, b = 5;

        // Act
        int result = calculator.Multiply(a, b);

        // Assert
        Assert.Equal(20, result);
    }

    [Fact]
    public void Multiply_ByZero_ReturnsZero()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int a = 9, b = 0;

        // Act
        int result = calculator.Multiply(a, b);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void Multiply_Negative_Numbers_ReturnsPositiveProduct()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int a = -3, b = -4;

        // Act
        int result = calculator.Multiply(a, b);

        // Assert
        Assert.Equal(12, result);
    }

    [Fact]
    public void Divide_Positive_Numbers_ReturnsCorrectQuotient()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int a = 10, b = 2;

        // Act
        double result = calculator.Divide(a, b);

        // Assert
        Assert.Equal(5.0, result);
    }

    [Fact]
    public void Divide_NotEvenNumbers_ReturnsFraction()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int a = 7, b = 2;

        // Act
        double result = calculator.Divide(a, b);

        // Assert
        Assert.Equal(3.5, result);
    }

    [Fact]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int a = 5, b = 0;

        // Act & Assert
        Assert.Throws<DivideByZeroException>(() => calculator.Divide(a, b));
    }

    [Fact]
    public void Factorial_OfZero_ReturnsOne()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int n = 0;

        // Act
        int result = calculator.Factorial(n);

        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public void Factorial_OfOne_ReturnsOne()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int n = 1;

        // Act
        int result = calculator.Factorial(n);

        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public void Factorial_OfPositiveNumber_ReturnsCorrectValue()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int n = 5;

        // Act
        int result = calculator.Factorial(n);

        // Assert
        Assert.Equal(120, result);
    }

    [Fact]
    public void Factorial_OfNegativeNumber_ThrowsArgumentException()
    {
        // Arrange
        var calculator = new CalculatorApp.Calculator();
        int n = -3;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => calculator.Factorial(n));
    }
}