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

        var adjConditions = new List<ILiteral>();

        for (var i = 0; i < adjacentPairs.Length; i++)
        {
            var a = adjacentPairs[i][0];
            var b = adjacentPairs[i][1];

            var d_p = model.NewBoolVar($"D_P_{i}");
            var p_d = model.NewBoolVar($"P_D_{i}");

            // Dominika - Przemek
            model.Add(seats[a] == (int)Person.Dominika).OnlyEnforceIf(d_p);
            model.Add(seats[b] == (int)Person.Przemek).OnlyEnforceIf(d_p);

            // Przemek - Dominika
            model.Add(seats[a] == (int)Person.Przemek).OnlyEnforceIf(p_d);
            model.Add(seats[b] == (int)Person.Dominika).OnlyEnforceIf(p_d);

            adjConditions.Add(d_p);
            adjConditions.Add(p_d);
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

        var oppConditions = new List<ILiteral>();

        for (var i = 0; i < oppositePairs.Length; i++)
        {
            var a = oppositePairs[i][0];
            var b = oppositePairs[i][1];

            var d_i = model.NewBoolVar($"D_I_{i}");
            var i_d = model.NewBoolVar($"I_D_{i}");

            model.Add(seats[a] == (int)Person.Dominika).OnlyEnforceIf(d_i);
            model.Add(seats[b] == (int)Person.Iza).OnlyEnforceIf(d_i);

            model.Add(seats[a] == (int)Person.Iza).OnlyEnforceIf(i_d);
            model.Add(seats[b] == (int)Person.Dominika).OnlyEnforceIf(i_d);

            oppConditions.Add(d_i);
            oppConditions.Add(i_d);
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

        var diagConditions = new List<ILiteral>();

        for (var i = 0; i < diagonalPairs.Length; i++)
        {
            var a = diagonalPairs[i][0];
            var b = diagonalPairs[i][1];

            var n_k = model.NewBoolVar($"N_K_{i}");
            var k_n = model.NewBoolVar($"K_N_{i}");

            model.Add(seats[a] == (int)Person.Natalia).OnlyEnforceIf(n_k);
            model.Add(seats[b] == (int)Person.Kamil).OnlyEnforceIf(n_k);

            model.Add(seats[a] == (int)Person.Kamil).OnlyEnforceIf(k_n);
            model.Add(seats[b] == (int)Person.Natalia).OnlyEnforceIf(k_n);

            diagConditions.Add(n_k);
            diagConditions.Add(k_n);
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