USE MyDatabase;
GO

SELECT
    OBJECT_NAME(parent_id) AS Таблица,
    name AS Триггер,
    OBJECT_DEFINITION(object_id) AS Код
FROM sys.triggers
WHERE parent_id IN (
    OBJECT_ID(N'dbo.Товары'),
    OBJECT_ID(N'dbo.Остатки'),
    OBJECT_ID(N'dbo.Размеры')
);

SELECT
    TABLE_NAME,
    COLUMN_NAME,
    DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN (N'Товары', N'Остатки', N'Размеры')
ORDER BY TABLE_NAME, ORDINAL_POSITION;