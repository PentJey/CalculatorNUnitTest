[TestFixture]
public class CalculatorTests
{
    public required Calculator _calculator;

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        _calculator = new Calculator();
    }

    [Test]
    public void Add_PositiveNumbers_ReturnsCorrect()
    {
        var result = _calculator.Add(2, 3);
        Assert.That(5, Is.EqualTo(result));
    }

    [TestCase(10, 5, 5)]
    [TestCase(5, 10, -5)]
    public void Sub_ValidInputs_ReturnsCorrect(int a, int b, int expected)
    {
        Assert.That(expected, Is.EqualTo(_calculator.Sub(a, b)));
    }

    [Test]
    public void Divide_ByZero_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _calculator.Divide(10, 0));
    }

    [Test]
    public void Divide_ValidInputs_DoesNotThrowException(
        [Random(1.0, 1.000, 100)] int a,
        [Random(1.0, 1000.0, 100)] int b
    )
    {
        Assert.DoesNotThrow(() => _calculator.Divide(a, b));
    }

    [TestCaseSource(nameof(MultiplyCases))]
    public void MultiplyTest(int a, int b, int expected)
    {
        Assert.That(expected, Is.EqualTo(_calculator.Mul(a, b)));
    }

    public static object[] MultiplyCases =
    {
        new object[] {13, 3, 39},
        new object[] {13, 3, 39},
        new object[] {13, 3, 39},
        new object[] {13, 3, 39}
    };
}
