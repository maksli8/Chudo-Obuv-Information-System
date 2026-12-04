SELECT
    Артикул,
    Наименование,
    Производитель,
    CASE
        WHEN Фото IS NULL THEN 'НЕТ ФОТО'
        ELSE 'ЕСТЬ ФОТО'
    END AS СтатусФото
FROM dbo.Товары
ORDER BY Наименование;