namespace Tumakov12.Rationals;

/// <summary>
/// Рациональное число (дробь) для упражнения 12.2.
/// Дробь всегда хранится в несократимом виде с положительным знаменателем.
/// </summary>
public sealed class Rational
{
    public int Numerator { get; }
    public int Denominator { get; }

    public Rational(int numerator, int denominator)
        : this((long)numerator, denominator)
    {
    }

    private Rational(long numerator, long denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException("Знаменатель не может быть равен нулю.");
        }

        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        long gcd = Gcd(Math.Abs(numerator), denominator);
        numerator /= gcd;
        denominator /= gcd;

        if (numerator < int.MinValue || numerator > int.MaxValue ||
            denominator < 1 || denominator > int.MaxValue)
        {
            throw new OverflowException("Результат дроби выходит за пределы типа int.");
        }

        Numerator = (int)numerator;
        Denominator = (int)denominator;
    }

    private static long Gcd(long a, long b)
    {
        while (b != 0)
        {
            long temp = a % b;
            a = b;
            b = temp;
        }

        return a == 0 ? 1 : a;
    }

    public int CompareTo(Rational? other)
    {
        if (other is null)
        {
            return 1;
        }

        long left = (long)Numerator * other.Denominator;
        long right = (long)other.Numerator * Denominator;
        return left.CompareTo(right);
    }

    public override string ToString()
    {
        return $"{Numerator}/{Denominator}";
    }

    public override bool Equals(object? obj)
    {
        return obj is Rational other
               && Numerator == other.Numerator
               && Denominator == other.Denominator;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Numerator, Denominator);
    }

    public static Rational operator +(Rational left, Rational right)
    {
        return new Rational(
            (long)left.Numerator * right.Denominator + (long)right.Numerator * left.Denominator,
            (long)left.Denominator * right.Denominator);
    }

    public static Rational operator -(Rational left, Rational right)
    {
        return new Rational(
            (long)left.Numerator * right.Denominator - (long)right.Numerator * left.Denominator,
            (long)left.Denominator * right.Denominator);
    }

    public static Rational operator *(Rational left, Rational right)
    {
        return new Rational(
            (long)left.Numerator * right.Numerator,
            (long)left.Denominator * right.Denominator);
    }

    public static Rational operator /(Rational left, Rational right)
    {
        if (right.Numerator == 0)
        {
            throw new DivideByZeroException("Деление на ноль.");
        }

        return new Rational(
            (long)left.Numerator * right.Denominator,
            (long)left.Denominator * right.Numerator);
    }

    /// <summary>
    /// Остаток от деления: left - trunc(left / right) * right.
    /// Как и для вещественных чисел C#, знак остатка совпадает со знаком делимого.
    /// </summary>
    public static Rational operator %(Rational left, Rational right)
    {
        if (right.Numerator == 0)
        {
            throw new DivideByZeroException("Остаток от деления на ноль.");
        }

        long quotientNumerator = (long)left.Numerator * right.Denominator;
        long quotientDenominator = (long)left.Denominator * right.Numerator;
        long truncatedQuotient = quotientNumerator / quotientDenominator;
        var quotient = new Rational(truncatedQuotient, 1);
        return left - right * quotient;
    }

    /// <summary>Увеличение дроби на единицу.</summary>
    public static Rational operator ++(Rational value)
    {
        return new Rational((long)value.Numerator + value.Denominator, value.Denominator);
    }

    /// <summary>Уменьшение дроби на единицу.</summary>
    public static Rational operator --(Rational value)
    {
        return new Rational((long)value.Numerator - value.Denominator, value.Denominator);
    }

    public static bool operator ==(Rational? left, Rational? right)
    {
        return object.Equals(left, right);
    }

    public static bool operator !=(Rational? left, Rational? right)
    {
        return !object.Equals(left, right);
    }

    public static bool operator <(Rational left, Rational right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator >(Rational left, Rational right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(Rational left, Rational right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(Rational left, Rational right)
    {
        return left.CompareTo(right) >= 0;
    }

    /// <summary>Преобразование дроби в целое число (отбрасывание дробной части).</summary>
    public static explicit operator int(Rational value)
    {
        return value.Numerator / value.Denominator;
    }

    /// <summary>Преобразование дроби в число с плавающей точкой float.</summary>
    public static explicit operator float(Rational value)
    {
        return (float)value.Numerator / value.Denominator;
    }

    /// <summary>Преобразование целого числа в дробь.</summary>
    public static implicit operator Rational(int value)
    {
        return new Rational(value, 1);
    }

    /// <summary>Преобразование float в дробь (приближённое, с точностью до 6 знаков).</summary>
    public static explicit operator Rational(float value)
    {
        if (float.IsNaN(value) || float.IsInfinity(value))
        {
            throw new OverflowException("Нельзя преобразовать NaN или бесконечность в дробь.");
        }

        if (value == 0f)
        {
            return new Rational(0, 1);
        }

        const int maxScale = 6;
        double scaled = value;
        int scale = 0;

        while (Math.Abs(scaled - Math.Round(scaled)) > 1e-6 && scale < maxScale)
        {
            scaled *= 10;
            scale++;
        }

        long numerator = (long)Math.Round(scaled);
        long denominator = 1;
        for (int i = 0; i < scale; i++)
        {
            denominator *= 10;
        }

        return new Rational(numerator, denominator);
    }
}
