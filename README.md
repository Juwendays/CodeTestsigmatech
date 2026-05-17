# CodeTest

Solusi 5 soal coding test (.NET 8 console app).

## Persyaratan

- .NET 8 SDK ([download](https://dotnet.microsoft.com/download))

## Cara Menjalankan

Dari folder `CodeTest/`:

```bash
# Build sekali
dotnet build

# Menu interaktif (pilih soal lewat angka 1-5, 0 untuk keluar)
dotnet run

# Atau langsung jalankan satu soal tertentu
dotnet run -- 1   # Soal 1
dotnet run -- 2   # Soal 2
dotnet run -- 3   # Soal 3
dotnet run -- 4   # Soal 4
dotnet run -- 5   # Soal 5 (tampilkan info SQL)
```

Saat menu muncul, ketik angka pilihan lalu Enter.

---

## Soal 1: Sorting & Alokasi Payment

Mengalokasikan nominal payment ke daftar tagihan berdasarkan **due date terlama**.

### Cara pakai
1. Pilih `1` di menu.
2. Aplikasi menampilkan daftar tagihan (hardcoded 6 baris).
3. Masukkan nominal payment, contoh: `200000` lalu Enter.

### Contoh

```
Masukkan nominal payment: 200000

Input Payment = 200,000
No Tagihan  Due Date              Total     Alokasi
Tagihan#1   10 Jan 23           165,000     165,000
Tagihan#3   20 Jan 23           130,000      35,000
Tagihan#5   10 Feb 23            95,500           -
Tagihan#2   15 Feb 23            80,000           -
Tagihan#4   25 Mar 23           416,000           -
Tagihan#6   17 Aug 23           523,000           -
```

### Skenario error
- Payment `< 0` → `[MessageBox] Input payment tidak boleh negatif`
- Payment `= 0` → `[MessageBox] Input payment tidak boleh 0`
- Payment > total semua tagihan → `[MessageBox] Payment melebihi total tagihan. Sisa kelebihan: X`
- Bukan angka → `[MessageBox] Input tidak valid. Harus berupa angka`

---

## Soal 2: Perhitungan Penalty

Menghitung penalty keterlambatan pembayaran dengan rumus `A × 2permill × B`.

- `A` = nominal yang terlambat dibayar (atau sisa unpaid)
- `B` = hari keterlambatan (dari pembayaran sebelumnya / due date)
- `2 permill` = `0.002`

### Cara pakai
Pilih `2` di menu — tidak perlu input, dataset sudah hardcoded sesuai spec.

### Output

```
No Tagihan    No Penalty   Tagihan Overdue  Hari Telat  Amount Penalty
Tagihan#1              1                 0           0               0
Tagihan#3              1           130,000          31           8,060
Tagihan#5              1            95,500          10           1,910
Tagihan#2              1            30,000          10             600
Tagihan#2              2            50,000          15           1,500
Tagihan#4              1           366,000          30          21,960
```

Logika `cursorDate` menggeser ke tanggal pembayaran terakhir, sehingga partial payment kedua dihitung dari payment sebelumnya, bukan dari due date.

---

## Soal 3: Score Counting

Hitung skor sebuah deret angka. Aturan:
- Angka `8` → `+5` poin
- Angka genap lain → `+1` poin
- Angka ganjil → `+3` poin

### Cara pakai
1. Pilih `3` di menu.
2. Ketik deret angka per baris (pisah koma/spasi), lalu Enter.
3. Aplikasi langsung mencetak hasilnya. Ulangi sebanyak yang mau.
4. Enter kosong untuk keluar.

### Contoh

```
> 1,2,3,4,5
Input: [1,2,3,4,5] -> Output: 11
> 15,25,35
Input: [15,25,35] -> Output: 9
> 8,8
Input: [8,8] -> Output: 10
>             (Enter kosong → keluar)
```

### Skenario error
- Token bukan angka → `[MessageBox] 'X' bukan angka yang valid`
- Input kosong → keluar dari loop

---

## Soal 4: Patterns

Print 4 pattern (`A`, `B`, `C`, `D`) untuk nilai `n` yang diinput.

### Cara pakai
1. Pilih `4` di menu.
2. Masukkan `n` (bilangan bulat positif), contoh: `5`.

### Contoh (n = 5)

```
Pattern A      Pattern B      Pattern C          Pattern D
1              1              1                  1 10 11 20 21
22             21             121                2  9 12 19 22
333            321            12321              3  8 13 18 23
4444           4321           1234321            4  7 14 17 24
55555          54321          123454321          5  6 15 16 25
```

### Skenario error
- Bukan angka → `[MessageBox] Input tidak valid. Harus berupa angka`
- `n <= 0` → `[MessageBox] Nilai n harus lebih dari 0`

---

## Struktur Project

```
CodeTest/
├── Program.cs                      # Menu utama + dispatcher
├── Soal1_PaymentAllocation.cs      # Alokasi payment
├── Soal2_PenaltyCalculation.cs     # Penalty calculation
├── Soal3_ScoreCounting.cs          # Score counting
├── Soal4_Patterns.cs               # 4 patterns
├── Soal5_DatabaseQueries.sql       # SQL queries
└── CodeTest.csproj                 # .NET 8 project file
```
