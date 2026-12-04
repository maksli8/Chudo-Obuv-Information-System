USE MyDatabase;
GO

SELECT
    Артикул,
    Наименование,
    ИмяФайлаФото,
    CASE
        WHEN Фото IS NULL THEN N'Нет фото'
        ELSE N'Фото загружено'
    END AS СтатусФото
FROM dbo.Товары
WHERE Артикул LIKE N'CHU%'
ORDER BY Артикул;