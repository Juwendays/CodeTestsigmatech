using System.Text;

namespace CodeTest;

// Soal 4: Algoritma #2 - Print 4 patterns untuk nilai n (contoh n = 5)
public static class Soal4_Patterns
{
    public static string PatternA(int n)
    {
        var sb = new StringBuilder();
        for (int i = 1; i <= n; i++)
        {
            for (int j = 0; j < i; j++) sb.Append(i);
            sb.AppendLine();
        }
        return sb.ToString();
    }

    public static string PatternB(int n)
    {
        var sb = new StringBuilder();
        for (int i = 1; i <= n; i++)
        {
            for (int j = i; j >= 1; j--) sb.Append(j);
            sb.AppendLine();
        }
        return sb.ToString();
    }

    public static string PatternC(int n)
    {
        var sb = new StringBuilder();
        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= i; j++) sb.Append(j);
            for (int j = i - 1; j >= 1; j--) sb.Append(j);
            sb.AppendLine();
        }
        return sb.ToString();
    }

    public static string PatternD(int n)
    {
        var grid = new int[n, n];
        int value = 1;
        for (int col = 0; col < n; col++)
        {
            if (col % 2 == 0)
            {
                for (int row = 0; row < n; row++)
                    grid[row, col] = value++;
            }
            else
            {
                for (int row = n - 1; row >= 0; row--)
                    grid[row, col] = value++;
            }
        }

        int width = (n * n).ToString().Length + 1;
        var sb = new StringBuilder();
        for (int row = 0; row < n; row++)
        {
            for (int col = 0; col < n; col++)
                sb.Append(grid[row, col].ToString().PadLeft(width));
            sb.AppendLine();
        }
        return sb.ToString();
    }

    public static void Run()
    {
        Console.WriteLine("=== Soal 4: Patterns ===\n");
        Console.Write("Masukkan nilai n (bilangan bulat positif): ");

        var input = Console.ReadLine();
        if (!int.TryParse(input, out var n))
        {
            Console.WriteLine("[MessageBox] Input tidak valid. Harus berupa angka.");
            return;
        }
        if (n <= 0)
        {
            Console.WriteLine("[MessageBox] Nilai n harus lebih dari 0.");
            return;
        }

        Console.WriteLine($"\n--- n = {n} ---\n");
        Console.Write(PatternA(n));
        Console.WriteLine("");
        Console.Write(PatternB(n));
        Console.WriteLine("");
        Console.Write(PatternC(n));
        Console.WriteLine("");
        Console.Write(PatternD(n));
    }
}
