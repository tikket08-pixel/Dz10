using System;

namespace Tumakov12.Rationals
{
    public class Rational
    {
        public int Numerator;
        public int Denominator;

        public Rational(int numerator, int denominator) : this((long)numerator, denominator)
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

            if (numerator < int.MinValue || numerator > int.MaxValue || denominator < 1 || denominator > int.MaxValue)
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

            if (a == 0)
            {
                return 1;
            }

            return a;
        }

        public int CompareTo(Rational other)
        {
            if (other == null)
            {
                return 1;
            }

            long left = (long)Numerator * other.Denominator;
            long right = (long)other.Numerator * Denominator;
            return left.CompareTo(right);
        }

        public override string ToString()
        {
            return Numerator + "/" + Denominator;
        }

        public override bool Equals(object obj)
        {
            Rational other = obj as Rational;
            if (other == null)
            {
                return false;
            }

            return Numerator == other.Numerator && Denominator == other.Denominator;
        }

        public override int GetHashCode()
        {
            return Numerator.GetHashCode() * 31 + Denominator.GetHashCode();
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

        public static Rational operator %(Rational left, Rational right)
        {
            if (right.Numerator == 0)
            {
                throw new DivideByZeroException("Остаток от деления на ноль.");
            }

            long quotientNumerator = (long)left.Numerator * right.Denominator;
            long quotientDenominator = (long)left.Denominator * right.Numerator;
            long truncatedQuotient = quotientNumerator / quotientDenominator;
            Rational quotient = new Rational(truncatedQuotient, 1);
            return left - right * quotient;
        }

        public static Rational operator ++(Rational value)
        {
            return new Rational((long)value.Numerator + value.Denominator, value.Denominator);
        }

        public static Rational operator --(Rational value)
        {
            return new Rational((long)value.Numerator - value.Denominator, value.Denominator);
        }

        public static bool operator ==(Rational left, Rational right)
        {
            if ((object)left == null && (object)right == null)
            {
                return true;
            }

            if ((object)left == null || (object)right == null)
            {
                return false;
            }

            return left.Equals(right);
        }

        public static bool operator !=(Rational left, Rational right)
        {
            return !(left == right);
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

        public static explicit operator int(Rational value)
        {
            return value.Numerator / value.Denominator;
        }

        public static explicit operator float(Rational value)
        {
            return (float)value.Numerator / value.Denominator;
        }

        public static implicit operator Rational(int value)
        {
            return new Rational(value, 1);
        }

        public static explicit operator Rational(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new OverflowException("Нельзя преобразовать NaN или бесконечность в дробь.");
            }

            long numerator = (long)Math.Round(value * 1000000.0);
            return new Rational(numerator, 1000000);
        }
    }
}
