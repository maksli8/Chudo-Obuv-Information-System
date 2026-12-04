SELECT
    Артикул,
    IDРазмер,
    Количество
FROM dbo.Остатки
WHERE Артикул = N'CHU013'
  AND IDРазмер = 4;