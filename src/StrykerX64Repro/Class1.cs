namespace StrykerX64Repro;

public class Calculator
{
    public int Add(int a, int b) => a + b;

    public int Subtract(int a, int b) => a - b;

    public bool IsPositive(int number) => number > 0;

    public string Classify(int score)
    {
        if (score >= 90)
            return "A";
        if (score >= 80)
            return "B";
        if (score >= 70)
            return "C";
        return "F";
    }
}
