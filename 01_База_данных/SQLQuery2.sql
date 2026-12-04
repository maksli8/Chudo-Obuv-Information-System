USE MyDatabase;
GO

SELECT
    Артикул,
    Наименование,
    CASE
        WHEN Фото IS NULL THEN 'ФОТО НЕТ'
        ELSE 'ФОТО ЕСТЬ'
    END AS СтатусФото,
    Цена
FROM dbo.vw_КаталогОбуви
ORDER BY Наименование;