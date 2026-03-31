using Google.OrTools.Sat;

namespace PzO;

internal static class Program
{
    private static void Main()
    {
        var model = new CpModel();

        // miejsca jako zmienne
        var seats = new IntVar[8];
        for (var i = 0; i < 8; i++)
        {
            seats[i] = model.NewIntVar(0, 7, ((Seat)i).ToString());
        }

        // każdy siedzi raz
        model.AddAllDifferent(seats);

        // ---------------------------
        // 1. Gospodarze na końcach
        // ---------------------------
        var table = model.AddAllowedAssignments([
            seats[(int)Seat.HeadLeft],
            seats[(int)Seat.HeadRight]
        ]);

        table.AddTuple(new long[]
        {
            (int)Person.Aniela,
            (int)Person.Krzysztof
        });

        table.AddTuple(new long[]
        {
            (int)Person.Krzysztof,
            (int)Person.Aniela
        });
        
        int[][] adjacentPairs =
        [
            // góra
            [(int)Seat.L1, (int)Seat.L2],
            [(int)Seat.L2, (int)Seat.L3],

            // dół
            [(int)Seat.R1, (int)Seat.R2],
            [(int)Seat.R2, (int)Seat.R3],

            // lewy koniec
            [(int)Seat.HeadLeft, (int)Seat.L1],
            [(int)Seat.HeadLeft, (int)Seat.R1],

            // prawy koniec
            [(int)Seat.HeadRight, (int)Seat.L3],
            [(int)Seat.HeadRight, (int)Seat.R3]
        ];

        var adjConditions = new BoolVar[adjacentPairs.Length];

        for (var i = 0; i < adjacentPairs.Length; i++)
        {
            var b = model.NewBoolVar($"adj_{i}");

            model.Add(seats[adjacentPairs[i][0]] == (int)Person.Dominika).OnlyEnforceIf(b);
            model.Add(seats[adjacentPairs[i][1]] == (int)Person.Przemek).OnlyEnforceIf(b);

            adjConditions[i] = b;
        }

        model.AddBoolOr(adjConditions);

        // ---------------------------
        // 3. Dominika naprzeciwko Izy
        // ---------------------------
        int[][] oppositePairs =
        [
            [(int)Seat.L1, (int)Seat.R1],
            [(int)Seat.L2, (int)Seat.R2],
            [(int)Seat.L3, (int)Seat.R3]
        ];

        var oppConditions = new BoolVar[oppositePairs.Length];

        for (var i = 0; i < oppositePairs.Length; i++)
        {
            var b = model.NewBoolVar($"opp_{i}");

            model.Add(seats[oppositePairs[i][0]] == (int)Person.Dominika).OnlyEnforceIf(b);
            model.Add(seats[oppositePairs[i][1]] == (int)Person.Iza).OnlyEnforceIf(b);

            oppConditions[i] = b;
        }

        model.AddBoolOr(oppConditions);

        // ---------------------------
        // 4. Natalia i Kamil po przekątnej
        // ---------------------------
        int[][] diagonalPairs =
        [
            [(int)Seat.L1, (int)Seat.R3],
            [(int)Seat.L3, (int)Seat.R1]
        ];

        var diagConditions = new BoolVar[diagonalPairs.Length];

        for (var i = 0; i < diagonalPairs.Length; i++)
        {
            var b = model.NewBoolVar($"diag_{i}");

            model.Add(seats[diagonalPairs[i][0]] == (int)Person.Natalia).OnlyEnforceIf(b);
            model.Add(seats[diagonalPairs[i][1]] == (int)Person.Kamil).OnlyEnforceIf(b);

            diagConditions[i] = b;
        }

        model.AddBoolOr(diagConditions);

        // ---------------------------
        // Solve
        // ---------------------------
        var solver = new CpSolver();
        var status = solver.Solve(model);

        if (status is CpSolverStatus.Feasible or CpSolverStatus.Optimal)
        {
            Console.WriteLine("Rozsadzenie:\n");

            for (var i = 0; i < 8; i++)
            {
                var person = (Person)solver.Value(seats[i]);
                Console.WriteLine($"{(Seat)i}: {person}");
            }
        }
        else
        {
            Console.WriteLine("Brak rozwiązania");
        }
    }
}