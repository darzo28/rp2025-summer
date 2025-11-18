using System;

namespace GeometryLib.Tests;

public class Point2DTests
{
    [Theory]
    [MemberData(nameof(ConstructorTestData))]
    public void Can_sets_properties(double x, double y)
    {
        Point2D p = new(x, y);
        Assert.Equal(x, p.X, precision: Point2D.Precision);
        Assert.Equal(y, p.Y, precision: Point2D.Precision);
    }

    public static TheoryData<double, double> ConstructorTestData()
    {
        return new TheoryData<double, double>
        {
            { 1, 1 },
            { -1, -1 },
            { 1.1, 1.1 },
            { 0, 0 },
            { double.MinValue, double.MinValue },
            { -double.MaxValue, -double.MaxValue },
            { double.MaxValue, double.MaxValue },
        };
    }

    [Theory]
    [MemberData(nameof(EqualityTestData))]
    public void Can_check_equality(Point2D point1, Point2D point2, bool expected)
    {
        Assert.Equal(expected, point1.Equals(point2));
        Assert.Equal(expected, point2.Equals(point1));
        Assert.Equal(expected, point1 == point2);
        Assert.Equal(!expected, point1 != point2);
    }

    public static TheoryData<Point2D, Point2D, bool> EqualityTestData()
    {
        return new TheoryData<Point2D, Point2D, bool>
        {
            // Одинаковые точки
            { new Point2D(0, 0), new Point2D(0, 0), true },
            { new Point2D(1.1, 1.1), new Point2D(1.1, 1.1), true },
            { new Point2D(-1, -1), new Point2D(-1, -1), true },

            // Разные точки
            { new Point2D(0, 0), new Point2D(1, 0), false },
            { new Point2D(0, 0), new Point2D(0, 1), false },
            { new Point2D(1.0, 1.1), new Point2D(1.1, 1.1), false },
            { new Point2D(-1, -1), new Point2D(-2, -1), false },

            // Точки с различием меньше чем максимальное отклонение
            { new Point2D(1.0, 1.0), new Point2D(1.0 + Point2D.Tolerance / 2, 1.0), true },
            { new Point2D(1.0, 1.0), new Point2D(1.0, 1.0 + Point2D.Tolerance / 2), true },

            // Точки с различием больше чем максимальное отклонение
            { new Point2D(1.0, 1.0), new Point2D(1.0 + Point2D.Tolerance, 1.0), false },
            { new Point2D(1.0, 1.0), new Point2D(1.0, 1.0 + Point2D.Tolerance), false },
        };
    }

    [Theory]
    [MemberData(nameof(EqualityObjectTestData))]
    public void Can_check_equality_with_object(object? obj, bool expected)
    {
        Point2D point = new(1, 2);
        Assert.Equal(expected, point.Equals(obj));
    }

    public static TheoryData<object?, bool> EqualityObjectTestData()
    {
        return new TheoryData<object?, bool>
        {
            { null, false },
            { 'c', false },
            { "string", false },
            { 1, false },
            { 1.1, false },
            { true, false },
            { (object)new Point2D(1, 2), true },
        };
    }

    [Fact]
    public void Can_return_same_hash_code_for_equal_points()
    {
        Point2D point1 = new(1, 1);
        Point2D point2 = new(1, 1);

        Assert.Equal(point1.GetHashCode(), point2.GetHashCode());
    }

    [Theory]
    [MemberData(nameof(StringTestData))]
    public void Can_return_string_format(Point2D point, string expectedString)
    {
        string result = point.ToString();
        Assert.Equal(expectedString, result);
    }

    public static TheoryData<Point2D, string> StringTestData()
    {
        return new TheoryData<Point2D, string>
        {
            { new Point2D(0, 0), "Point(0, 0)" },
            { new Point2D(1, 1), "Point(1, 1)" },
            { new Point2D(-1, -1), "Point(-1, -1)" },
            { new Point2D(1.1, 1.1), "Point(1.1, 1.1)" },
        };
    }

    [Theory]
    [MemberData(nameof(DistanceTestData))]
    public void Can_calculate_distance(Point2D m, Point2D n, double expectedDistance)
    {
        Assert.Equal(expectedDistance, m.DistanceTo(n), precision: Point2D.Precision);
    }

    public static TheoryData<Point2D, Point2D, double> DistanceTestData()
    {
        return new TheoryData<Point2D, Point2D, double>
        {
            { new Point2D(0, 0), new Point2D(0, 0), 0 },
            { new Point2D(1, 1), new Point2D(1, 0), 1 },
            { new Point2D(0, 0), new Point2D(3, 4), 5 },
            { new Point2D(1, 1), new Point2D(4, 5), 5 },
            { new Point2D(-1, -1), new Point2D(2, 3), 5 },
            { new Point2D(1.1, 1.0), new Point2D(1.0, 1.0), 0.1 },
        };
    }
}