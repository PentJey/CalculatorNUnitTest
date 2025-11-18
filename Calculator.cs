public class Calculator
{
    public int Add(int a, int b) => a + b;

    public int Sub(int a, int b) => a - b;

    public int Mul(int a, int b) => a * b;

    public int Divide(int a, int b)
    {
        if (b == 0)
            throw new ArgumentException("Division by zero is not allowed.");

        return a / b;
    }
}
