namespace CW5.Variant00;

public class Class1
{
  public class Number : INumber
  {
    protected double _number;

    public double Real => _number;
    public virtual double Abs => Math.Abs(_number);
    public int Sign => Math.Sign(_number);

    public Number(double number)
    {
      if (number == null) return;
      _number = number;
    }

    public virtual void Sum(INumber number)
    {
      if (number == null) return;
      _number += number.Real;
    }

    public virtual void Sub(INumber number)
    {
      if (number == null) return;
      _number -= number.Real;
    }

    public virtual void Mul(INumber number)
    {
      if (number == null) return;
      _number *= number.Real;
    }

    public virtual void Div(INumber number)
    {
      if (number == null) return;
      if (number.Real == 0) return;
      _number /= number.Real;
    }

    public virtual void Neg()
    {
      _number *= -1;
    }
  }

  public class ComplexNumber : Number, IComplexNumber
  {
    private double _imaginary;
    private int _isign;

    public double Imaginary => _imaginary;
    public double ISign => _isign;

    public void Sum(IComplexNumber number)
    {
      if (number == null) return;
      _number += number.Real;
      _imaginary += number.Imaginary * number.ISign;
    }

    public void Sub(IComplexNumber number)
    {
      if (number == null) return;
      _number -= number.Real;
      _imaginary -= number.Imaginary * number.ISign;
    }

    public void Mul(IComplexNumber number)
    {
      if (number == null) return;
      _number = _number * number.Real + _imaginary * _isign * number.Imaginary * number.ISign;
      _imaginary = _imaginary * _isign * number.Imaginary * number.ISign;
    }

    public void Div(IComplexNumber number)
    {
      if (number == null) return;
      if (number.Real == 0) return;
      _number /= number.Real;
      _imaginary += number.Imaginary * number.ISign;
    }

    public void Neg()
    {
      _number *= -1;
    }
  }


}
