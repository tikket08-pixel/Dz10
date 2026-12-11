namespace tumakov10.Number
{
    public class ComplexNumber
    {
        //Поля класса - действительная и мнимая части
        public double Real { get; set; }
        public double Imaginary { get; set; }

        //Конструктор для инициализации комплексного числа
        public ComplexNumber(double real = 0, double imaginary = 0)
        {
            this.Real = real;
            this.Imaginary = imaginary;
        }

        //Операция сложения
        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real + b.Real, a.Imaginary + b.Imaginary);
        }

        //Операция вычитания
        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real - b.Real, a.Imaginary - b.Imaginary);
        }

        //Операция умножения
        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
        {
            double realPart = a.Real * b.Real - a.Imaginary * b.Imaginary;
            double imagPart = a.Real * b.Imaginary + a.Imaginary * b.Real;
            return new ComplexNumber(realPart, imagPart);
        }

        //Проверка на равенство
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


        //Перегрузка метода ToString() для красивого отображения комплексного числа
        public override string ToString()
        {
            if (Imaginary >= 0)
            {
                return $"{Real}+{Imaginary}i";
            }
            else
            {
                return $"{Real}{Imaginary}i"; // Для отрицательной мнимой части автоматически добавляется минус
            }
        }
    }
}
