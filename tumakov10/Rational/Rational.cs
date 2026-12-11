namespace tumakov10.Rational
{
    public class Rational
    {
        private int numerator;      // Числитель
        private int denominator;    // Знаменатель

        //Свойства для доступа к полям
        public int Numerator
        {
            get { return numerator; }
            set { numerator = value; }
        }

        public int Denominator
        {
            get { return denominator; }
            set
            {
                if (value == 0)
                {
                    throw new ArgumentException("Знаменатель не может быть нулевым.");
                }
                denominator = value;
            }
        }

        //Конструктор с инициализацией числителя и знаменателя
        public Rational(int num, int den)
        {
            if (den == 0)
            {
                throw new ArgumentException("Знаменатель не может быть нулевым.");
            }
            Numerator = num;
            Denominator = den;
        }

        //Преобразование строки в объект Rational
        public static implicit operator Rational(string str)
        {
            try
            {
                string[] parts = str.Split('/');
                return new Rational(Convert.ToInt32(parts[0]), Convert.ToInt32(parts[1]));
            }
            catch
            {
                throw new FormatException("Ошибка формата дроби.");
            }
        }

        //Преобразование в строку
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        //Преобразование в целое число
        public static explicit operator int(Rational r)
        {
            return r.Numerator / r.Denominator;
        }

        //Преобразование в вещественное число
        public static explicit operator double(Rational r)
        {
            return (double)r.Numerator / r.Denominator;
        }

        //Сложение(+)
        public static Rational operator +(Rational left, Rational right)
        {
            int newNumerator = left.Numerator * right.Denominator + right.Numerator * left.Denominator;
            int newDenominator = left.Denominator * right.Denominator;
            return Reduce(new Rational(newNumerator, newDenominator)); // Сокращаем дробь
        }
        //Вычитание(-)
        public static Rational operator -(Rational left, Rational right)
        {
            int newNumerator = left.Numerator * right.Denominator - right.Numerator * left.Denominator;
            int newDenominator = left.Denominator * right.Denominator;
            return Reduce(new Rational(newNumerator, newDenominator)); // Сокращаем дробь
        }
        //Умножение(*)
        public static Rational operator *(Rational left, Rational right)
        {
            return Reduce(new Rational(left.Numerator * right.Numerator, left.Denominator * right.Denominator));
        }

        //Деление(/)
        public static Rational operator /(Rational left, Rational right)
        {
            if (right.Numerator == 0)
                throw new DivideByZeroException("Деление на ноль невозможно.");
            return Reduce(new Rational(left.Numerator * right.Denominator, left.Denominator * right.Numerator));
        }

        //Остаток(%)
        public static Rational operator %(Rational left, Rational right)
        {
            int remainder = left.Numerator % right.Numerator;
            return new Rational(remainder, left.Denominator);
        }

        //(++)
        public static Rational operator ++(Rational rational)
        {
            return rational + new Rational(1, 1);
        }

        //(--)
        public static Rational operator --(Rational rational)
        {
            return rational - new Rational(1, 1);
        }
        //Равенство(==)
        public static bool operator ==(Rational left, Rational right)
        {
            return Equals(left, right);
        }

        //Неравенство(!=)
        public static bool operator !=(Rational left, Rational right)
        {
            return !Equals(left, right);
        }

        //Больше(>)
        public static bool operator >(Rational left, Rational right)
        {
            return left.CompareTo(right) > 0;
        }

        //Меньше(<)
        public static bool operator <(Rational left, Rational right)
        {
            return left.CompareTo(right) < 0;
        }

        //Больше или равно(>=)
        public static bool operator >=(Rational left, Rational right)
        {
            return left.CompareTo(right) >= 0;
        }

        //Меньше или равно(<=)
        public static bool operator <=(Rational left, Rational right)
        {
            return left.CompareTo(right) <= 0;
        }

        //Реализация метода CompareTo для сортировки и сравнений
        public int CompareTo(Rational other)
        {
            return (this.Numerator * other.Denominator).CompareTo(this.Denominator * other.Numerator);
        }

        //Реализация метода Equals()
        public override bool Equals(object obj)
        {
            if (!(obj is Rational))
            {
                return false;
            }
            Rational r = (Rational)obj;
            return this.Numerator * r.Denominator == this.Denominator * r.Numerator;
        }

        //Реализация метода GetHashCode()
        public override int GetHashCode()
        {
            return Numerator ^ Denominator;
        }

        //Приведение дроби к несократимому виду
        public static Rational Reduce(Rational fraction)
        {
            int gcd = GCD(fraction.Numerator, fraction.Denominator);
            return new Rational(fraction.Numerator / gcd, fraction.Denominator / gcd);
        }

        //Алгоритм для нахождения наибольшего общего делителя
        public static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return Math.Abs(a);
        }
    }
}
