-- Soal 5: Database Query


--1) Query untuk mendapatkan duplicate data berdasarkan 1 field.
--    Misal table "Customer" dan field "Email".
SELECT  Email,
        COUNT(*) AS JumlahDuplikat
FROM    Customer
GROUP BY Email
HAVING  COUNT(*) > 1;


-- 2) Query untuk menemukan data yang missing dari TableB
--    berdasarkan 1 field (misal field "Id").

SELECT  a.Id, a.Name
FROM    TableA a
LEFT JOIN TableB b ON b.Id = a.Id
WHERE   b.Id IS NULL;


-- 3) Total Undue (belum jatuh tempo) dan Total Overdue (sudah jatuh tempo)
--    Tanggal hari ini = '2023-03-25'.
--    Data set sama seperti soal A (Table Tagihan).
SELECT
    SUM(CASE WHEN DueDate >= '2023-03-25' THEN Total ELSE 0 END) AS TotalUndue,
    SUM(CASE WHEN DueDate <  '2023-03-25' THEN Total ELSE 0 END) AS TotalOverdue
FROM Tagihan;

