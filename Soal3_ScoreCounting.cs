namespace CodeTest;

// Soal 3: Algoritma #1 - Score Counting
// Aturan:
//   - angka 8 di array  -> menghasilakan +5 poin (tidak digabung dengan poin even)
//   - angka genap -> menghasilkan +1 poin
//   - angka ganjil -> menghasilkan +3 poin

public static class Soal3_ScoreCounting
{
    public static int CalculateScore(IEnumerable<int> numbers)
    {
        ArgumentNullException.ThrowIfNull(numbers);

        int score = 0;
        foreach (var n in numbers)
        {
            if (n == 8) score += 5;
            else if (n % 2 == 0) score += 1;
            else score += 3;
        }
        return score;
    }

    public static void Run()
    {
        Console.WriteLine("=== Soal 3: Score Counting ===\n");
        Console.WriteLine("Aturan: angka 8 -> +5, genap lain -> +1, ganjil -> +3");
        Console.WriteLine("Masukkan deret angka per baris (contoh: 1,2,3,4,5). Enter kosong untuk selesai.\n");

        while (true)
        {
            Console.Write("> ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) break;

            var tokens = input.Split(
                [',', ' ', ';'],
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            var numbers = new List<int>();
            var invalid = false;
            foreach (var token in tokens)
            {
                if (!int.TryParse(token, out var n))
                {
                    Console.WriteLine($"[MessageBox] '{token}' bukan angka yang valid.");
                    invalid = true;
                    break;
                }
                numbers.Add(n);
            }
            if (invalid || numbers.Count == 0) continue;

            var score = CalculateScore(numbers);
            Console.WriteLine($"Input: [{string.Join(",", numbers)}] -> Output: {score}");
        }
    }
}
