namespace CodeTest;

public static class Program
{
    public static void Main(string[] args)
    {
        if (args.Length > 0 && int.TryParse(args[0], out var pick))
        {
            RunOne(pick);
            return;
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("============================");
            Console.WriteLine("  Code Test - Pilih Soal");
            Console.WriteLine("============================");
            Console.WriteLine("  1. Sorting & Alokasi Payment");
            Console.WriteLine("  2. Perhitungan Penalty");
            Console.WriteLine("  3. Algoritma #1 (Score)");
            Console.WriteLine("  4. Algoritma #2 (4 Patterns)");
            Console.WriteLine("  0. Keluar");
            Console.Write("Pilihan: ");

            var input = Console.ReadLine();
            if (!int.TryParse(input, out var choice))
            {
                Console.WriteLine("Input invalid.");
                continue;
            }

            if (choice == 0) break;
            RunOne(choice);
        }
    }

    private static void RunOne(int choice)
    {
        Console.WriteLine();
        switch (choice)
        {
            case 1: Soal1_PaymentAllocation.Run(); break;
            case 2: Soal2_PenaltyCalculation.Run(); break;
            case 3: Soal3_ScoreCounting.Run(); break;
            case 4: Soal4_Patterns.Run(); break;
            default:
                Console.WriteLine("Pilihan tidak dikenal.");
                break;
        }
    }
}
