public static class PythagoreanTriplet
{
    public static IEnumerable<(int a, int b, int c)> TripletsWithSum(int sum)
    {
        List<(int a, int b, int c)> response = new();
        for (int a = 1; a < sum / 3; a++)
        {
            for (int b = a + 1; b <= (sum - a - 1) / 2; b++)
            {
                int c = sum - a - b;
                if (a * a + b * b == c * c)
                {
                    response.Add((a, b, c));
                }
            }
        }
        return response;
    }
}