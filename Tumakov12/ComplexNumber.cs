using System;
using System.Globalization;

namespace Tumakov12.ComplexNumbers
{
    public class ComplexNumber
    {
        private const double Epsilon = 1e-9;

        public double Real;
        public double Imaginary;

        public ComplexNumber(double real = 0, double imaginary = 0)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public static ComplexNumber operator +(ComplexNumber left, ComplexNumber right)
        {
            return new ComplexNumber(left.Real + right.Real, left.Imaginary + right.Imaginary);
        }

        public static ComplexNumber operator -(ComplexNumber left, ComplexNumber right)
        {
            return new ComplexNumber(left.Real - right.Real, left.Imaginary - right.Imaginary);
        }

        public static ComplexNumber operator *(ComplexNumber left, ComplexNumber right)
        {
            double real = left.Real * right.Real - left.Imaginary * right.Imaginary;
            double imaginary = left.Real * right.Imaginary + left.Imaginary * right.Real;
            return new ComplexNumber(real, imaginary);
        }

        public override bool Equals(object obj)
        {
            ComplexNumber other = obj as ComplexNumber;
            if (other == null)
            {
                return false;
            }

            return Math.Abs(Real - other.Real) < Epsilon &&
                   Math.Abs(Imaginary - other.Imaginary) < Epsilon;
        }

        public override int GetHashCode()
        {
            return Math.Round(Real, 9).GetHashCode() ^ Math.Round(Imaginary, 9).GetHashCode();
        }

        public static bool operator ==(ComplexNumber left, ComplexNumber right)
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

        public static bool operator !=(ComplexNumber left, ComplexNumber right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            string realText = Real.ToString("0.###", CultureInfo.InvariantCulture);

            if (Math.Abs(Imaginary) < Epsilon)
            {
                return realText;
            }

            string sign = Imaginary >= 0 ? "+" : "-";
            string imaginaryText = Math.Abs(Imaginary).ToString("0.###", CultureInfo.InvariantCulture);
            return realText + sign + imaginaryText + "i";
        }
    }
}
