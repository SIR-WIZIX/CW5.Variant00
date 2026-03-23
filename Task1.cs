namespace CW5.Variant00;

public class Task1
{
  public struct Number : INumber
  {
    private double _number;

    public double Real => _number;
    public double Abs => Math.Abs(_number);
    public int Sign => Math.Sign(_number);

    public Number(double number)
    {
      if (number == null) return;
      _number = number;
    }

    public void Sum(INumber number)
    {
      if (number == null) return;
      _number += number.Real;
    }

    public void Sub(INumber number)
    {
      if (number == null) return;
      _number -= number.Real;
    }

    public void Mul(INumber number)
    {
      if (number == null) return;
      _number *= number.Real;
    }

    public void Div(INumber number)
    {
      if (number == null) return;
      if (number.Real == 0) return;
      _number /= number.Real;
    }

    public void Neg()
    {
      _number *= -1;
    }
  }

}
