namespace tumakov10.Number
{
    public class ComplexNumber
    {
        
        public double Real { get; set; }
        public double Imaginary { get; set; }

        
        public ComplexNumber(double real = 0, double imaginary = 0)
        {
            this.Real = real;
            this.Imaginary = imaginary;
        }

        
        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real + b.Real, a.Imaginary + b.Imaginary);
        }

        
        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real - b.Real, a.Imaginary - b.Imaginary);
        }

        
        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
        {
            double realPart = a.Real * b.Real - a.Imaginary * b.Imaginary;
            double imagPart = a.Real * b.Imaginary + a.Imaginary * b.Real;
            return new ComplexNumber(realPart, imagPart);
        }

        
        public override bool Equals(object obj)
        {
            if (!(obj is ComplexNumber))
            {
                return false;
            }

            var other = (ComplexNumber)obj;
            return Math.Abs(this.Real - other.Real) < Double.Epsilon &&
                   Math.Abs(this.Imaginary - other.Imaginary) < Double.Epsilon;
        }


       
        public override string ToString()
        {
            if (Imaginary >= 0)
            {
                return $"{Real}+{Imaginary}i";
            }
            else
            {
                return $"{Real}{Imaginary}i"; 
            }
        }
    }
}
