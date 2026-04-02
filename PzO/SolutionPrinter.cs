using Google.OrTools.Sat;

namespace PzO;

internal class SolutionPrinter(IntVar[] seats) : CpSolverSolutionCallback
{
    public int SolutionCount { get; private set; }

    public override void OnSolutionCallback()
    {
        SolutionCount++;

        Console.WriteLine($"\nRozwiązanie #{SolutionCount}");

        for (var i = 0; i < seats.Length; i++)
        {
            var person = (Person)Value(seats[i]);
            Console.WriteLine($"{(Seat)i}: {person}");
        }
    }
}