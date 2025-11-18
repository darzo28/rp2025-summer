namespace GeometryLib.Tests;

public class Circle2DTests
{
    [Theory]
    [MemberData(nameof(ConstructorSuccessTestData))]
    public void Can_create_circle(Point2D center, double radius)
    {
        Circle2D c = new(center, radius);
        Assert.Equal(center, c.Center);
        Assert.Equal(radius, c.Radius, precision: Circle2D.Precision);
    }

    public static TheoryData<Point2D, double> ConstructorSuccessTestData()
    {
        return new TheoryData<Point2D, double>
        {
            { new Point2D(0, 0), 1 },
            { new Point2D(0, 0), 1.1 },
            { new Point2D(0, 0), Point2D.Tolerance },
            { new Point2D(0, 0), double.MaxValue },
            { new Point2D(-double.MaxValue, double.MaxValue), double.MaxValue },
        };
    }

    [Theory]
    [MemberData(nameof(ConstructorNotSuccessTestData))]
    public void Cannot_create_circle_with_nonpositive_radius(Point2D center, double radius)
    {
        Assert.Throws<ArgumentException>(() => new Circle2D(center, radius));
    }

    public static TheoryData<Point2D, double> ConstructorNotSuccessTestData()
    {
        return new TheoryData<Point2D, double>
        {
            { new Point2D(0, 0), 0 },
            { new Point2D(0, 0), Point2D.Tolerance / 2 },
            { new Point2D(0, 0), -1 },
            { new Point2D(0, 0), -1.1 },
            { new Point2D(0, 0), -double.MaxValue },
        };
    }

    [Theory]
    [MemberData(nameof(DiameterTestData))]
    public void Can_get_diameter(Circle2D c, double expectedDiameter)
    {
        Assert.Equal(expectedDiameter, c.Diameter, precision: Circle2D.Precision);
    }

    public static TheoryData<Circle2D, double> DiameterTestData()
    {
        return new TheoryData<Circle2D, double>
        {
            { new Circle2D(new Point2D(0, 0), 1), 2 },
            { new Circle2D(new Point2D(0, 0), 0.5), 1 },
            { new Circle2D(new Point2D(0, 0), Point2D.Tolerance), 2 * Point2D.Tolerance },
            { new Circle2D(new Point2D(0, 0), double.MaxValue), 2 * double.MaxValue },
        };
    }

    [Theory]
    [MemberData(nameof(CircumferenceTestData))]
    public void Can_get_circumference(Circle2D c, double expectedCircumference)
    {
        Assert.Equal(expectedCircumference, c.Circumference, precision: Circle2D.Precision);
    }

    public static TheoryData<Circle2D, double> CircumferenceTestData()
    {
        return new TheoryData<Circle2D, double>
        {
            { new Circle2D(new Point2D(0, 0), 1), 2 * Math.PI },
            { new Circle2D(new Point2D(0, 0), 0.5), Math.PI },
            { new Circle2D(new Point2D(0, 0), Point2D.Tolerance), 2 * Math.PI * Point2D.Tolerance },
            { new Circle2D(new Point2D(0, 0), double.MaxValue), 2 * Math.PI * double.MaxValue },
        };
    }

    [Theory]
    [MemberData(nameof(AreaTestData))]
    public void Can_get_area(Circle2D c, double expectedArea)
    {
        Assert.Equal(expectedArea, c.Area, precision: Circle2D.Precision);
    }

    public static TheoryData<Circle2D, double> AreaTestData()
    {
        return new TheoryData<Circle2D, double>
        {
            { new Circle2D(new Point2D(0, 0), 1), Math.PI },
            { new Circle2D(new Point2D(0, 0), 0.5), 0.25 * Math.PI },
            { new Circle2D(new Point2D(0, 0), Point2D.Tolerance), Math.PI * Math.Pow(Point2D.Tolerance, 2) },
            { new Circle2D(new Point2D(0, 0), double.MaxValue), Math.PI * Math.Pow(double.MaxValue, 2) },
        };
    }

    [Theory]
    [MemberData(nameof(DistanceToPointTestData))]
    public void Can_calculate_distance_to_point(Circle2D c, Point2D p, double expectedDistance)
    {
        Assert.Equal(expectedDistance, c.DistanceTo(p), precision: Circle2D.Precision);
    }

    public static TheoryData<Circle2D, Point2D, double> DistanceToPointTestData()
    {
        return new TheoryData<Circle2D, Point2D, double>
        {
            { new Circle2D(new Point2D(0, 0), 1), new Point2D(0, 0), 0 },
            { new Circle2D(new Point2D(0, 0), 1), new Point2D(0.5, 0), 0 },
            { new Circle2D(new Point2D(0, 0), 1), new Point2D(1, 0), 0 },
            { new Circle2D(new Point2D(0, 0), 1), new Point2D(2, 0), 1 },
        };
    }

    [Theory]
    [MemberData(nameof(DistanceToCircleTestData))]
    public void Can_calculate_distance_to_circle(Circle2D m, Circle2D n, double expectedDistance)
    {
        Assert.Equal(expectedDistance, m.DistanceTo(n), precision: Circle2D.Precision);
    }

    public static TheoryData<Circle2D, Circle2D, double> DistanceToCircleTestData()
    {
        return new TheoryData<Circle2D, Circle2D, double>
        {
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(1, 0), 1), 0 },
            { new Circle2D(new Point2D(0, 0), 2), new Circle2D(new Point2D(0, 1), 1), 0 },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(0, 2), 1), 0 },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(0, 3), 1), 1 },
        };
    }

    [Theory]
    [MemberData(nameof(ContainsPointTestData))]
    public void Can_check_circle_contains_point(Circle2D c, Point2D p, bool expected)
    {
        Assert.Equal(expected, c.Contains(p));
    }

    public static TheoryData<Circle2D, Point2D, bool> ContainsPointTestData()
    {
        return new TheoryData<Circle2D, Point2D, bool>
        {
            { new Circle2D(new Point2D(0, 0), 1), new Point2D(0, 0), true },
            { new Circle2D(new Point2D(0, 0), 1), new Point2D(0.5, 0.5), true },
            { new Circle2D(new Point2D(0, 0), 1), new Point2D(1, 0), true },
            { new Circle2D(new Point2D(0, 0), 1), new Point2D(1.1, 0), false },
            { new Circle2D(new Point2D(0, 0), 1), new Point2D(0, 1.1), false },
        };
    }

    [Theory]
    [MemberData(nameof(ContainsCircleTestData))]
    public void Can_check_circle_contains_circle(Circle2D m, Circle2D n, bool expected)
    {
        Assert.Equal(expected, m.Contains(n));
    }

    public static TheoryData<Circle2D, Circle2D, bool> ContainsCircleTestData()
    {
        return new TheoryData<Circle2D, Circle2D, bool>
        {
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(0, 0), 1), true },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(0, 0), 0.5), true },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(0.5, 0), 0.5), true },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(1, 0), 1), false },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(0, 0), 2), false },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(1, 0), 0.5), false },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(0, 1), 1), false },
        };
    }

    [Theory]
    [MemberData(nameof(IntersectsWithTestData))]
    public void Can_check_circle_intersects_with_circle(Circle2D m, Circle2D n, bool expected)
    {
        Assert.Equal(expected, m.IntersectsWith(n));
    }

    public static TheoryData<Circle2D, Circle2D, bool> IntersectsWithTestData()
    {
        return new TheoryData<Circle2D, Circle2D, bool>
        {
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(0, 0), 1), true },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(1, 0), 1), true },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(0.5, 0), 0.5), true },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(1, 0), 0.5), true },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(0, 0), 0.5), true },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(0, 0), 2), true },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(0, 3), 1), false },
            { new Circle2D(new Point2D(0, 0), 1), new Circle2D(new Point2D(0, 2), 0.5), false },
        };
    }

    [Theory]
    [MemberData(nameof(StringTestData))]
    public void Can_return_string_format(Circle2D circle, string expectedString)
    {
        string result = circle.ToString();
        Assert.Equal(expectedString, result);
    }

    public static TheoryData<Circle2D, string> StringTestData()
    {
        return new TheoryData<Circle2D, string>
        {
            { new Circle2D(new Point2D(0, 0), 1), "Circle(Center: Point(0, 0), Radius: 1)" },
            { new Circle2D(new Point2D(1, 1), 1), "Circle(Center: Point(1, 1), Radius: 1)" },
            { new Circle2D(new Point2D(-1, -1), 1), "Circle(Center: Point(-1, -1), Radius: 1)" },
            { new Circle2D(new Point2D(1.1, 1.1), 1.5), "Circle(Center: Point(1.1, 1.1), Radius: 1.5)" },
        };
    }
}