SELECT
    Артикул,
    Наименование,
    CASE
        WHEN Фото IS NULL THEN 'НЕТ ФОТО'
        ELSE 'ФОТО ЕСТЬ'
    END AS НаличиеФото,
    DATALENGTH(Фото) AS РазмерФото
FROM dbo.Товары
ORDER BY Наименование;