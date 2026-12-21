using Xunit;
using CalculatorApi;

public class CalculatorTests
{
    [Fact]
    public void Add_ReturnsCorrectSum()
    {
        var calculator = new Calculator();

        Assert.Equal(5, calculator.Add(2, 3));
    }
}