using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace refactor;

public class Calculator
{
    private decimal _value;

    public Calculator(decimal startValue)
    {
        _value = startValue;
    }

    public decimal Run(CalcType calcType, decimal input)
    {
        throw new NotImplementedException();
    }

    public decimal Rollback()
    {
        throw new NotImplementedException();
    }
}

public enum CalcType
{
    Add,
    Subtract,
    Divide,
    Multiply,
}

[TestClass]
public class Tests
{
    [TestMethod]
    public void AddsTwoNumbers()
    {
        Calculator calculator = new Calculator(5);

        Assert.AreEqual(6, calculator.Run(CalcType.Add, 1));
    }

    [TestMethod]
    public void SubtractsTwoNumbers()
    {
        Calculator calculator = new Calculator(5);

        Assert.AreEqual(3, calculator.Run(CalcType.Subtract, 2));
    }

    [TestMethod]
    public void DividesTwoNumbers()
    {
        Calculator calculator = new Calculator(10);

        Assert.AreEqual(2, calculator.Run(CalcType.Divide, 5));
    }

    [TestMethod]
    public void MultipliesTwoNumbers()
    {
        Calculator calculator = new Calculator(2);

        Assert.AreEqual(20, calculator.Run(CalcType.Multiply, 10));
    }

    [TestMethod]
    public void IncrementalOperations()
    {
        Calculator calculator = new Calculator(2);

        calculator.Run(CalcType.Multiply, 10);
        calculator.Run(CalcType.Divide, 5);
        calculator.Run(CalcType.Add, 5);

        Assert.AreEqual(8, calculator.Run(CalcType.Subtract, 1));
    }

    [TestMethod]
    public void RollbackOnce()
    {
        Calculator calculator = new Calculator(2);

        calculator.Run(CalcType.Multiply, 10);

        Assert.AreEqual(2, calculator.Rollback());
    }

    [TestMethod]
    public void RollbackMultiple()
    {
        Calculator calculator = new Calculator(2);

        calculator.Run(CalcType.Multiply, 10);
        calculator.Run(CalcType.Add, 5);

        Assert.AreEqual(20, calculator.Rollback());
        Assert.AreEqual(2, calculator.Rollback());
    }

    [TestMethod]
    public void RollbackWhenNoOperations_ReturnsStartValue()
    {
        Calculator calculator = new Calculator(2);

        Assert.AreEqual(2, calculator.Rollback());
    }
}
