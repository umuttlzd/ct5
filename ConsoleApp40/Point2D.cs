readonly struct Point2D
{
    public double X { get; }
    public double Y { get; }

    public Point2D(double x, double y)
    {
        X = x;
        Y = y;
    }

    public Point2D Move(double dx, double dy)
    {
        return new Point2D(X + dx, Y + dy);
    }

    public override string ToString() => $"({X}, {Y})";
}