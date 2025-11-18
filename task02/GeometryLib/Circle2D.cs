using System.Globalization;

namespace GeometryLib;

public class Circle2D
{
    // Максимальное отклонение, при котором координаты всё ещё считаются равными.
    public const double Tolerance = 1e-10;

    // Количество знаков после запятой у максимального отклонения.
    public const int Precision = 10;

    public Circle2D(Point2D center, double radius)
    {
        if (radius < Tolerance)
        {
            throw new ArgumentException("Radius must be positive");
        }

        Center = center;
        Radius = radius;
    }

    /// <summary>
    /// Возвращает центр круга.
    /// </summary>
    public Point2D Center { get; }

    /// <summary>
    /// Возвращает радиус круга.
    /// </summary>
    public double Radius { get; }

    /// <summary>
    ///  Возвращает диаметр.
    /// </summary>
    public double Diameter => 2 * Radius;

    /// <summary>
    ///  Возвращает длину окружности.
    /// </summary>
    public double Circumference => 2 * Math.PI * Radius;

    /// <summary>
    ///  Возвращает площадь круга.
    /// </summary>
    public double Area => Math.PI * Math.Pow(Radius, 2);

    /// <summary>
    ///  Возвращает расстояние от данной точки до ближайшей точки окружности.
    /// </summary>
    public double DistanceTo(Point2D p)
    {
        return Math.Max(0, Center.DistanceTo(p) - Radius);
    }

    /// <summary>
    ///  Возвращает расстояние между ближайшими друг к другу точками окружностей.
    /// </summary>
    public double DistanceTo(Circle2D c)
    {
        return Math.Max(0, Center.DistanceTo(c.Center) - Radius - c.Radius);
    }

    /// <summary>
    ///  Проверяет, лежит ли точка внутри круга.
    /// </summary>
    public bool Contains(Point2D p)
    {
        return Center.DistanceTo(p) <= Radius;
    }

    /// <summary>
    ///  Проверяет, лежит ли другой круг полностью внутри этого круга.
    /// </summary>
    public bool Contains(Circle2D other)
    {
        return (Center.DistanceTo(other.Center) + other.Radius) <= Radius;
    }

    /// <summary>
    ///  Проверяет, пересекаются ли два круга.
    /// </summary>
    public bool IntersectsWith(Circle2D other)
    {
        return Center.DistanceTo(other.Center) <= other.Radius + Radius;
    }

    public override string ToString()
    {
        IFormatProvider provider = CultureInfo.InvariantCulture;
        return $"Circle(Center: {Center}, Radius: {Radius.ToString(provider)})";
    }
}