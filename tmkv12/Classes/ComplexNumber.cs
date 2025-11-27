namespace Tumakov_Lab12.Classes
{
    public class ComplexNumber
    {
        public double Real { get; set; }
        public double Imaginary { get; set; }

        public ComplexNumber(double real, double imag)
        {
            this.Real = real;
            this.Imaginary = imag;
        }

        public static ComplexNumber operator +(ComplexNumber c1, ComplexNumber c2)
        {
            return new ComplexNumber(c1.Real + c2.Real, c1.Imaginary + c2.Imaginary);
        }

        public static ComplexNumber operator -(ComplexNumber c1, ComplexNumber c2)
        {
            return new ComplexNumber(c1.Real - c2.Real, c1.Imaginary - c2.Imaginary);
        }

        public static ComplexNumber operator *(ComplexNumber c1, ComplexNumber c2)
        {
            return new ComplexNumber(c1.Real * c2.Real - c1.Imaginary * c2.Imaginary,
                                     c1.Real * c2.Imaginary + c1.Imaginary * c2.Real);
        }

        public static bool operator ==(ComplexNumber c1, ComplexNumber c2)
        {
            if ((object)c1 == null || (object)c2 == null) return false;
            return c1.Real == c2.Real && c1.Imaginary == c2.Imaginary;
        }

        public static bool operator !=(ComplexNumber c1, ComplexNumber c2)
        {
            return !(c1 == c2);
        }

        public override bool Equals(object obj)
        {
            if (obj is ComplexNumber) return this == (ComplexNumber)obj;
            return false;
        }

        public override int GetHashCode()
        {
            return Real.GetHashCode() ^ Imaginary.GetHashCode();
        }

        public override string ToString()
        {
            // Если мнимая часть положительная, ставим +, если отрицательная, минус сам выведется
            if (Imaginary >= 0)
                return Real + " + " + Imaginary + "i";
            else
                return Real + " " + Imaginary + "i";
        }
    }
}
