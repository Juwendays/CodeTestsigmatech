using System.Globalization;

namespace CodeTest;

// Soal 1: Sorting dan Alokasi Pembayaran
public static class Soal1_PaymentAllocation
{
    public record Tagihan(string NoTagihan, DateTime DueDate, decimal Total);

    public record AlokasiResult(Tagihan Tagihan, decimal Allocated);

    public static List<AlokasiResult> AllocatePayment(IEnumerable<Tagihan> tagihans, decimal payment)
    {
        if (payment < 0)
            throw new ArgumentException("Input payment tidak boleh negatif (< 0).", nameof(payment));

        if (payment == 0)
            throw new ArgumentException("Input payment tidak boleh 0.", nameof(payment));

        var list = tagihans?.ToList() ?? throw new ArgumentNullException(nameof(tagihans));

        if (list.Count == 0)
            throw new ArgumentException("Tidak ada tagihan yang dapat dialokasikan.", nameof(tagihans));

        if (list.Any(t => t.Total <= 0))
            throw new ArgumentException("Terdapat tagihan dengan nominal <= 0 (data invalid).", nameof(tagihans));

        if (list.GroupBy(t => t.NoTagihan).Any(g => g.Count() > 1))
            throw new ArgumentException("Terdapat duplikasi No Tagihan.", nameof(tagihans));

        var ordered = list.OrderBy(t => t.DueDate);

        var result = new List<AlokasiResult>();
        decimal remaining = payment;

        foreach (var t in ordered)
        {
            if (remaining <= 0)
            {
                result.Add(new AlokasiResult(t, 0m));
                continue;
            }

            var alloc = Math.Min(remaining, t.Total);
            result.Add(new AlokasiResult(t, alloc));
            remaining -= alloc;
        }

        if (remaining > 0)
        {
            throw new InvalidOperationException(
                $"Payment melebihi total tagihan. Sisa kelebihan: {remaining.ToString("N0", CultureInfo.InvariantCulture)}");
        }

        return result;
    }

    public static void Run()
    {
        var data = new List<Tagihan>
        {
            new("Tagihan#1", new DateTime(2023, 1, 10), 165_000m),
            new("Tagihan#2", new DateTime(2023, 2, 15),  80_000m),
            new("Tagihan#3", new DateTime(2023, 1, 20), 130_000m),
            new("Tagihan#4", new DateTime(2023, 3, 25), 416_000m),
            new("Tagihan#5", new DateTime(2023, 2, 10),  95_500m),
            new("Tagihan#6", new DateTime(2023, 8, 17), 523_000m),
        };

        Console.WriteLine("=== Soal 1: Payment Allocation ===\n");

        Console.WriteLine("Daftar tagihan:");
        Console.WriteLine($"{"No Tagihan",-12}{"Due Date",-15}{"Total",12}");
        foreach (var t in data)
        {
            var dueStr = t.DueDate.ToString("dd MMM yy", CultureInfo.InvariantCulture);
            Console.WriteLine($"{t.NoTagihan,-12}{dueStr,-15}{t.Total,12:N0}");
        }
        Console.WriteLine();

        Console.Write("Masukkan nominal payment: ");
        var input = Console.ReadLine();

        if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out var payment)
            && !decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out payment))
        {
            Console.WriteLine("[MessageBox] Input tidak valid. Harus berupa angka.");
            return;
        }

        Console.WriteLine();
        TestAllocation(data, payment);
    }

    private static void TestAllocation(List<Tagihan> data, decimal payment)
    {
        Console.WriteLine($"Input Payment = {payment.ToString("N0", CultureInfo.InvariantCulture)}");
        try
        {
            var result = AllocatePayment(data, payment);
            Console.WriteLine($"{"No Tagihan",-12}{"Due Date",-15}{"Total",12}{"Alokasi",12}");
            foreach (var r in result)
            {
                var alokasiStr = r.Allocated > 0
                    ? r.Allocated.ToString("N0", CultureInfo.InvariantCulture)
                    : "-";
                var dueStr = r.Tagihan.DueDate.ToString("dd MMM yy", CultureInfo.InvariantCulture);
                Console.WriteLine(
                    $"{r.Tagihan.NoTagihan,-12}" +
                    $"{dueStr,-15}" +
                    $"{r.Tagihan.Total,12:N0}" +
                    $"{alokasiStr,12}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[MessageBox] {ex.Message}");
        }
        Console.WriteLine();
    }

}
