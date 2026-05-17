using System.Globalization;

namespace CodeTest;

// Soal 2: Algoritma Perhitungan Penalty Keterlambatan
public static class Soal2_PenaltyCalculation
{
    public const decimal PermillRate = 2m / 1000m; // 2 permill

    public record Tagihan(string NoTagihan, DateTime DueDate, decimal Total);
    public record Payment(string NoPayment, string NoTagihan, DateTime PmtDate, decimal Amount);

    public record PenaltyRow(
        string NoTagihan,
        int NoPenalty,
        decimal TagihanOverdue,
        int HariKeterlambatan,
        decimal AmountPenalty);

    public static List<PenaltyRow> CalculatePenalty(
        IEnumerable<Tagihan> tagihans,
        IEnumerable<Payment> payments,
        DateTime today)
    {
        var rows = new List<PenaltyRow>();

        foreach (var t in tagihans.OrderBy(x => x.DueDate))
        {
            var pmts = payments
                .Where(p => p.NoTagihan == t.NoTagihan)
                .OrderBy(p => p.PmtDate)
                .ToList();

            decimal paid = 0m;
            DateTime cursorDate = t.DueDate;
            int seq = 0;
            bool anyLate = false;

            foreach (var p in pmts)
            {
                paid += p.Amount;
                if (p.PmtDate <= t.DueDate)
                {
                    cursorDate = p.PmtDate > cursorDate ? p.PmtDate : cursorDate;
                    continue;
                }

                anyLate = true;
                seq++;

                int days = (int)(p.PmtDate - cursorDate).TotalDays;
                if (days < 0) days = 0;

                decimal amountPenalty = Math.Round(p.Amount * PermillRate * days, 0, MidpointRounding.AwayFromZero);
                rows.Add(new PenaltyRow(t.NoTagihan, seq, p.Amount, days, amountPenalty));

                cursorDate = p.PmtDate;
            }

            decimal unpaid = t.Total - paid;
            if (unpaid > 0 && today > t.DueDate)
            {
                DateTime from = cursorDate > t.DueDate ? cursorDate : t.DueDate;
                int days = (int)(today - from).TotalDays;
                if (days < 0) days = 0;

                seq++;
                decimal amountPenalty = Math.Round(unpaid * PermillRate * days, 0, MidpointRounding.AwayFromZero);
                rows.Add(new PenaltyRow(t.NoTagihan, seq, unpaid, days, amountPenalty));
                anyLate = true;
            }

            if (!anyLate)
            {
                rows.Add(new PenaltyRow(t.NoTagihan, 1, 0m, 0, 0m));
            }
        }

        return rows;
    }

    public static void Run()
    {
        Console.WriteLine("=== Soal 2: Penalty Calculation ===\n");

        var tagihans = new List<Tagihan>
        {
            new("Tagihan#1", new DateTime(2023, 1, 10), 165_000m),
            new("Tagihan#3", new DateTime(2023, 1, 20), 130_000m),
            new("Tagihan#5", new DateTime(2023, 2, 10),  95_500m),
            new("Tagihan#2", new DateTime(2023, 2, 15),  80_000m),
            new("Tagihan#4", new DateTime(2023, 3, 30), 416_000m),
        };

        var payments = new List<Payment>
        {
            new("Payment#1", "Tagihan#1", new DateTime(2023, 1, 10), 165_000m),
            new("Payment#2", "Tagihan#3", new DateTime(2023, 2, 20), 130_000m),
            new("Payment#2", "Tagihan#5", new DateTime(2023, 2, 20),  95_500m),
            new("Payment#3", "Tagihan#2", new DateTime(2023, 2, 25),  30_000m),
            new("Payment#4", "Tagihan#2", new DateTime(2023, 3, 12),  50_000m),
            new("Payment#4", "Tagihan#4", new DateTime(2023, 3, 12),  50_000m),
        };

        var today = new DateTime(2023, 4, 29);

        var result = CalculatePenalty(tagihans, payments, today);

        Console.WriteLine($"{"No Tagihan",-12}{"No Penalty",12}{"Tagihan Overdue",18}{"Hari Telat",12}{"Amount Penalty",16}");
        foreach (var r in result)
        {
            Console.WriteLine(
                $"{r.NoTagihan,-12}" +
                $"{r.NoPenalty,12}" +
                $"{r.TagihanOverdue,18:N0}" +
                $"{r.HariKeterlambatan,12}" +
                $"{r.AmountPenalty,16:N0}");
        }
    }
}
