try
{
    Console.Write("Number of slices: ");
    int slices = int.Parse(Console.ReadLine());

    Console.Write("Number of people: ");
    int people = int.Parse(Console.ReadLine());

    int perPerson = slices / people;
    Console.WriteLine($"Each person gets {perPerson} whole slices.");
}
catch (FormatException)
{
    Console.WriteLine("Please enter whole numbers only.");
}
catch (DivideByZeroException)
{
    Console.WriteLine("You can't split a pizza among 0 people.");
}
finally
{
    Console.WriteLine("Order finished.");
}