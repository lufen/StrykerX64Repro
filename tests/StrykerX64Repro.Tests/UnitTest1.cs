namespace StrykerX64Repro.Tests;

public class CalculatorTests
{
    private readonly Calculator _calc = new();

    [Fact]
    public void Add_ReturnsSum() => Assert.Equal(5, _calc.Add(2, 3));

    [Fact]
    public void Subtract_ReturnsDifference() => Assert.Equal(1, _calc.Subtract(3, 2));

    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    public void IsPositive_ReturnsExpected(int number, bool expected) =>
        Assert.Equal(expected, _calc.IsPositive(number));

    [Theory]
    [InlineData(95, "A")]
    [InlineData(85, "B")]
    [InlineData(75, "C")]
    [InlineData(65, "F")]
    public void Classify_ReturnsCorrectGrade(int score, string expected) =>
        Assert.Equal(expected, _calc.Classify(score));
}
