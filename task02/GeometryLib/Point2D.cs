using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace GeometryLib;

public readonly struct Point2D(double x, double y)
{
    // Максимальное отклонение, при котором координаты всё ещё считаются равными.
    public const double Tolerance = 1e-10;

    // Количество знаков после запятой у максимального отклонения.
    public const int Precision = 10;

    /// <summary>
    ///  Координата по оси Ox.
    /// </summary>
    public double X { get; } = x;

    /// <summary>
    ///  Координата по оси Oy.
    /// </summary>
    public double Y { get; } = y;

    public static bool operator ==(Point2D left, Point2D right) => left.Equals(right);

    public static bool operator !=(Point2D left, Point2D right) => !(left == right);

    public double DistanceTo(Point2D p)
    {
        return Math.Sqrt(Math.Pow(p.X - X, 2) + Math.Pow(p.Y - Y, 2));
    }

    public bool Equals(Point2D other)
    {
        return Math.Abs(X - other.X) < Tolerance
               && Math.Abs(Y - other.Y) < Tolerance;
    }

    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        return obj is Point2D other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            Math.Round(X, Precision),
            Math.Round(Y, Precision));
    }

    public override string ToString()
    {
        IFormatProvider provider = CultureInfo.InvariantCulture;
        return $"Point({X.ToString(provider)}, {Y.ToString(provider)})";
    }
}