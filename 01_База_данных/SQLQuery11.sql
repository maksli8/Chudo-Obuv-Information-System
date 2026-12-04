USE MyDatabase;
GO

SELECT
    c.name AS Столбец,
    TYPE_NAME(c.user_type_id) AS Тип
FROM sys.columns c
WHERE c.object_id = OBJECT_ID(N'dbo.Остатки');

SELECT
    fk.name AS Связь,
    OBJECT_NAME(fk.parent_object_id) AS Таблица,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS Столбец,
    OBJECT_NAME(fk.referenced_object_id) AS СвязаннаяТаблица,
    COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS СвязанныйСтолбец
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc
    ON fk.object_id = fkc.constraint_object_id
WHERE fk.parent_object_id = OBJECT_ID(N'dbo.Остатки');