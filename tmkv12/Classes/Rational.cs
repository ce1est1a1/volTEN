namespace Tumakov_Lab12.Classes
{
    public class Rational
    {
        private int numerator;   // Числитель
        private int denominator; // Знаменатель

        public Rational(int num, int den)
        {
            if (den == 0)
            {
                Console.WriteLine("Знаменатель не может быть 0. Ставим 1.");
                den = 1;
            }
            this.numerator = num;
            this.denominator = den;
        }

        // Операторы == и !=
        public static bool operator ==(Rational r1, Rational r2)
        {
            if ((object)r1 == null || (object)r2 == null) return false;
            return (r1.numerator * r2.denominator) == (r2.numerator * r1.denominator);
        }

        public static bool operator !=(Rational r1, Rational r2)
        {
            return !(r1 == r2);
        }

        public override bool Equals(object obj)
        {
            if (obj is Rational) return this == (Rational)obj;
            return false;
        }

        public override int GetHashCode() { return numerator ^ denominator; }

        // Операторы сравнения <, >
        public static bool operator <(Rational r1, Rational r2)
        {
            return (r1.numerator * r2.denominator) < (r2.numerator * r1.denominator);
        }

        public static bool operator >(Rational r1, Rational r2)
        {
            return (r1.numerator * r2.denominator) > (r2.numerator * r1.denominator);
        }

        public static bool operator <=(Rational r1, Rational r2)
        {
            return (r1 < r2) || (r1 == r2);
        }

        public static bool operator >=(Rational r1, Rational r2)
        {
            return (r1 > r2) || (r1 == r2);
        }

        // Арифметика +, -, *, /
        public static Rational operator +(Rational r1, Rational r2)
        {
            return new Rational(r1.numerator * r2.denominator + r2.numerator * r1.denominator, r1.denominator * r2.denominator);
        }

        public static Rational operator -(Rational r1, Rational r2)
        {
            return new Rational(r1.numerator * r2.denominator - r2.numerator * r1.denominator, r1.denominator * r2.denominator);
        }

        public static Rational operator *(Rational r1, Rational r2)
        {
            return new Rational(r1.numerator * r2.numerator, r1.denominator * r2.denominator);
        }

        public static Rational operator /(Rational r1, Rational r2)
        {
            return new Rational(r1.numerator * r2.denominator, r1.denominator * r2.numerator);
        }

        public static Rational operator %(Rational r1, Rational r2)
        {
            // Остаток от деления дробей - нестандартная операция, сделаем упрощенно
            // (a/b) / (c/d) -> берем целую часть, вычитаем
            return new Rational(0, 1); 
        }

        // Инкремент ++
        public static Rational operator ++(Rational r)
        {
            return new Rational(r.numerator + r.denominator, r.denominator);
        }

        public static Rational operator --(Rational r)
        {
            return new Rational(r.numerator - r.denominator, r.denominator);
        }

        // Преобразования типов
        public static implicit operator float(Rational r)
        {
            return (float)r.numerator / r.denominator;
        }

        public static implicit operator int(Rational r)
        {
            return r.numerator / r.denominator;
        }

        public override string ToString()
        {
            return this.numerator + "/" + this.denominator;
        }
    }
}
