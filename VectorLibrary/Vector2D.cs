using System;

namespace VectorLibrary
{
    public class Vector2D
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Vector2D() : this(0, 0) { }

        public Vector2D(double x, double y)
        {
            X = x; Y = y;
        }

        public double Length
        {
            get { return Math.Sqrt(X * X + Y * Y); }
        }

        public override string ToString()
        {
            return $"({X}; {Y})";
        }

        public static Vector2D Parse(string s)
        {
            try
            {
                var parts = s.Split(new[] { ' ', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
                return new Vector2D(double.Parse(parts[0]), double.Parse(parts[1]));
            }
            catch
            {
                throw new FormatException("Невірний формат. Введіть два числа.");
            }
        }

        public static Vector2D operator +(Vector2D a, Vector2D b)
        {
            return new Vector2D(a.X + b.X, a.Y + b.Y);
        }

        public static Vector2D operator -(Vector2D a, Vector2D b)
        {
            return new Vector2D(a.X - b.X, a.Y - b.Y);
        }

        public static Vector2D operator *(Vector2D a, double scalar)
        {
            return new Vector2D(a.X * scalar, a.Y * scalar);
        }

        public static double operator *(Vector2D a, Vector2D b)
        {
            return a.X * b.X + a.Y * b.Y;
        }

        public static bool operator ==(Vector2D a, Vector2D b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
            return a.X == b.X && a.Y == b.Y;
        }

        public static bool operator !=(Vector2D a, Vector2D b) => !(a == b);

        public override bool Equals(object obj)
        {
            if (obj is Vector2D) return this == (Vector2D)obj;
            return false;
        }

        public override int GetHashCode() => X.GetHashCode() ^ Y.GetHashCode();

        public static bool operator >(Vector2D a, Vector2D b) => a.Length > b.Length;
        public static bool operator <(Vector2D a, Vector2D b) => a.Length < b.Length;

        public static bool operator true(Vector2D a) => a.Length > 0;
        public static bool operator false(Vector2D a) => a.Length == 0;

        public static explicit operator double(Vector2D a) => a.Length;
        public static implicit operator Vector2D(double x) => new Vector2D(x, 0);
    }
}