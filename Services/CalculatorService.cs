// Dosya: MauiHesapMakinesi/Services/CalculatorService.cs

using System.Globalization;

namespace MauiHesapMakinesi.Services;

public class CalculatorService
{
    private decimal _firstNumber;
    private string? _operator;
    private string _displayValue = "0";
    private bool _isNewEntry = true;
    private bool _isErrorState = false;

    public string DisplayValue => _displayValue;

    public void InputDigit(string digit)
    {
        if (_isErrorState) ClearAll();

        if (_isNewEntry)
        {
            _displayValue = "0";
            _isNewEntry = false;
        }

        if (_displayValue.Length >= 16) return;

        if (digit == "." && !_displayValue.Contains("."))
        {
            _displayValue += ".";
        }
        else if (digit != ".")
        {
            _displayValue = _displayValue == "0" ? digit : _displayValue + digit;
        }
    }

    public void InputOperator(string op)
    {
        if (_isErrorState) return;

        if (!_isNewEntry)
        {
            Calculate();
            if (_isErrorState) return;
        }
        
        _firstNumber = decimal.Parse(_displayValue, CultureInfo.InvariantCulture);
        _operator = op;
        _isNewEntry = true;
    }

    public void InputFunction(string function)
    {
        if (_isErrorState) return;

        try
        {
            var currentNumber = double.Parse(_displayValue, CultureInfo.InvariantCulture);
            double result = function switch
            {
                "√x" => currentNumber >= 0 ? Math.Sqrt(currentNumber) : throw new ArgumentException("Geçersiz giriş"),
                "x²" => Math.Pow(currentNumber, 2),
                "sin" => Math.Sin(currentNumber * Math.PI / 180.0),
                "cos" => Math.Cos(currentNumber * Math.PI / 180.0),
                "tan" => Math.Tan(currentNumber * Math.PI / 180.0),
                "log" => currentNumber > 0 ? Math.Log10(currentNumber) : throw new ArgumentException("Geçersiz giriş"),
                _ => throw new ArgumentException("Bilinmeyen fonksiyon")
            };
            _displayValue = result.ToString("G12", CultureInfo.InvariantCulture);
        }
        catch (Exception ex)
        {
            _displayValue = ex.Message;
            _isErrorState = true;
        }
        _isNewEntry = true;
    }

    public void Calculate()
    {
        if (_isNewEntry || string.IsNullOrEmpty(_operator)) return;

        try
        {
            var secondNumber = decimal.Parse(_displayValue, CultureInfo.InvariantCulture);
            decimal result = _operator switch
            {
                "+" => _firstNumber + secondNumber,
                "-" => _firstNumber - secondNumber,
                "×" => _firstNumber * secondNumber,
                "÷" => secondNumber != 0m ? _firstNumber / secondNumber : throw new DivideByZeroException(),
                _ => secondNumber
            };
            _displayValue = result.ToString("G12", CultureInfo.InvariantCulture);
        }
        catch (DivideByZeroException)
        {
            _displayValue = "Sıfıra bölünemez";
            _isErrorState = true;
        }
        _operator = null;
        _isNewEntry = true;
    }

    public void ClearAll()
    {
        _firstNumber = 0;
        _operator = null;
        _displayValue = "0";
        _isNewEntry = true;
        _isErrorState = false;
    }

    public void Backspace()
    {
        if (_isNewEntry || _isErrorState) return;
        _displayValue = _displayValue.Length > 1 ? _displayValue[..^1] : "0";
    }
}