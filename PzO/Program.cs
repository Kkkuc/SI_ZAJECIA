using Google.OrTools.Sat;

namespace PzO;

internal static class Program
{
    private static void Main()
    {
        var model = new CpModel();

        var seats = InitModel(model);

        AddHostsConstraint(model, seats);
        AddDominikaPrzemek(model, seats);
        AddDominikaIza(model, seats);
        AddNataliaKamil(model, seats);

        Solve(model, seats);
    }
    
    private static IntVar[] InitModel(CpModel model)
    {
        var seats = new IntVar[8];

        for (var i = 0; i < 8; i++)
        {
            seats[i] = model.NewIntVar(0, 7, ((Seat)i).ToString());
        }

        model.AddAllDifferent(seats);

        return seats;
    }

    private static void AddHostsConstraint(CpModel model, IntVar[] seats)
    {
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
    }

    private static void AddDominikaPrzemek(CpModel model, IntVar[] seats)
    {
        int[][] adjacentPairs =
        [
            [(int)Seat.L1, (int)Seat.L2],
            [(int)Seat.L2, (int)Seat.L3],
            [(int)Seat.R1, (int)Seat.R2],
            [(int)Seat.R2, (int)Seat.R3],
            [(int)Seat.HeadLeft, (int)Seat.L1],
            [(int)Seat.HeadLeft, (int)Seat.R1],
            [(int)Seat.HeadRight, (int)Seat.L3],
            [(int)Seat.HeadRight, (int)Seat.R3]
        ];

        var conditions = new List<ILiteral>();

        for (var i = 0; i < adjacentPairs.Length; i++)
        {
            var a = adjacentPairs[i][0];
            var b = adjacentPairs[i][1];

            var dP = model.NewBoolVar($"D_P_{i}");
            var pD = model.NewBoolVar($"P_D_{i}");

            model.Add(seats[a] == (int)Person.Dominika).OnlyEnforceIf(dP);
            model.Add(seats[b] == (int)Person.Przemek).OnlyEnforceIf(dP);

            model.Add(seats[a] == (int)Person.Przemek).OnlyEnforceIf(pD);
            model.Add(seats[b] == (int)Person.Dominika).OnlyEnforceIf(pD);

            conditions.Add(dP);
            conditions.Add(pD);
        }

        model.AddBoolOr(conditions);
    }

    private static void AddDominikaIza(CpModel model, IntVar[] seats)
    {
        int[][] oppositePairs =
        [
            [(int)Seat.L1, (int)Seat.R1],
            [(int)Seat.L2, (int)Seat.R2],
            [(int)Seat.L3, (int)Seat.R3]
        ];

        var conditions = new List<ILiteral>();

        for (var i = 0; i < oppositePairs.Length; i++)
        {
            var a = oppositePairs[i][0];
            var b = oppositePairs[i][1];

            var dI = model.NewBoolVar($"D_I_{i}");
            var iD = model.NewBoolVar($"I_D_{i}");

            model.Add(seats[a] == (int)Person.Dominika).OnlyEnforceIf(dI);
            model.Add(seats[b] == (int)Person.Iza).OnlyEnforceIf(dI);

            model.Add(seats[a] == (int)Person.Iza).OnlyEnforceIf(iD);
            model.Add(seats[b] == (int)Person.Dominika).OnlyEnforceIf(iD);

            conditions.Add(dI);
            conditions.Add(iD);
        }

        model.AddBoolOr(conditions);
    }

    private static void AddNataliaKamil(CpModel model, IntVar[] seats)
    {
        int[][] diagonalPairs =
        [
            [(int)Seat.L1, (int)Seat.R3],
            [(int)Seat.L3, (int)Seat.R1]
        ];

        var conditions = new List<ILiteral>();

        for (var i = 0; i < diagonalPairs.Length; i++)
        {
            var a = diagonalPairs[i][0];
            var b = diagonalPairs[i][1];

            var nK = model.NewBoolVar($"N_K_{i}");
            var kN = model.NewBoolVar($"K_N_{i}");

            model.Add(seats[a] == (int)Person.Natalia).OnlyEnforceIf(nK);
            model.Add(seats[b] == (int)Person.Kamil).OnlyEnforceIf(nK);

            model.Add(seats[a] == (int)Person.Kamil).OnlyEnforceIf(kN);
            model.Add(seats[b] == (int)Person.Natalia).OnlyEnforceIf(kN);

            conditions.Add(nK);
            conditions.Add(kN);
        }

        model.AddBoolOr(conditions);
    }

    private static void Solve(CpModel model, IntVar[] seats)
    {
        var solver = new CpSolver();

        // KLUCZOWE
        solver.StringParameters = "enumerate_all_solutions:true";

        var printer = new SolutionPrinter(seats);

        solver.Solve(model, printer);

        Console.WriteLine($"\nLiczba rozwiązań: {printer.SolutionCount}");
    }
}