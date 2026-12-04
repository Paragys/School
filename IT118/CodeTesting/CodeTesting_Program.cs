List<int> ratings = new List<int>();

try
{
    int average = AverageRating(ratings);
    Console.WriteLine($"Average rating: {average}");
}
catch (DivideByZeroException)
{
    Console.WriteLine("No ratings yet.");
}

Console.WriteLine("Page loaded.");

int AverageRating(List<int> values)
{
    int total = 0;
    foreach (int value in values)
    {
        total += value;
    }
    return total / values.Count;
}