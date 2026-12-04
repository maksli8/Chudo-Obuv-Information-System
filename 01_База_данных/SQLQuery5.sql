SELECT
    Артикул,
    Наименование,
    CASE
        WHEN Фото IS NULL THEN 'ФОТО ОТСУТСТВУЕТ'
        ELSE 'ФОТО ЕСТЬ'
    END AS СтатусФото,
    DATALENGTH(Фото) AS РазмерФото
FROM dbo.Товары
WHERE Артикул IN ('B431R5', 'C436G5', 'F427R5');