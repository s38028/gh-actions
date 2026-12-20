using MyApp;
using Xunit;

namespace MyApp.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_TwoPositiveNumbers_ReturnsSum()
    {
        Assert.Equal(5, Calculator.Add(2, 3));
    }

    [Fact]
    public void Add_TwoNegativeNumbers_ReturnsSum()
    {
        Assert.Equal(-5, Calculator.Add(-2, -3));
    }

    [Fact]
    public void Add_Zero_ReturnsSameNumber()
    {
        Assert.Equal(7, Calculator.Add(12, 0));
    }
}
