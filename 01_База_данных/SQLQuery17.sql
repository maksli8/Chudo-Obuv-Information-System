SELECT
    o.Артикул,
    t.Наименование,
    r.Размер,
    o.Количество
FROM dbo.Остатки o
JOIN dbo.Товары t
    ON t.Артикул = o.Артикул
JOIN dbo.Размеры r
    ON r.IDРазмер = o.IDРазмер
WHERE o.Артикул IN (
    N'B320R5',
    N'D268G5',
    N'J542F5',
    N'S634B5',
    N'CHU013'
)
ORDER BY o.Артикул, r.Размер;