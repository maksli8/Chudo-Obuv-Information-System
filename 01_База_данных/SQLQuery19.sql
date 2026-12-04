SELECT
    t.Артикул,
    r.Размер,
    o.Количество
FROM dbo.Остатки o
JOIN dbo.Товары t ON t.Артикул = o.Артикул
JOIN dbo.Размеры r ON r.IDРазмер = o.IDРазмер
WHERE t.Артикул = 'CHU013'
  AND r.Размер = 39;