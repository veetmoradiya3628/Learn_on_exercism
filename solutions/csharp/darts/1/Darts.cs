public static class Darts
{
    public static int Score(double x, double y)
    {
        double r = Math.Sqrt(x * x + y * y);
        if (r <= 1.0)
        {
            return 10;
        }
        else if (r <= 5.0)
        {
            return 5;
        }
        else if (r <= 10.0)
        {
            return 1;
        }
        else
        {
            return 0;
        }
    }
}
