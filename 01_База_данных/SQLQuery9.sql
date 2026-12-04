USE MyDatabase;
GO

-- Все столбцы таблицы размеров
SELECT
    c.name AS Столбец,
    TYPE_NAME(c.user_type_id) AS Тип,
    c.is_identity AS Автоинкремент
FROM sys.columns c
WHERE c.object_id = OBJECT_ID(N'dbo.Размеры');

-- Триггеры таблицы размеров
SELECT
    name AS ИмяТриггера,
    OBJECT_DEFINITION(object_id) AS КодТриггера
FROM sys.triggers
WHERE parent_id = OBJECT_ID(N'dbo.Размеры');

-- Проверка, принимает ли временная таблица дробный размер
DECLARE @Test TABLE (Размер DECIMAL(5,1));
INSERT INTO @Test VALUES (36.5), (37.5), (38.5);
SELECT * FROM @Test;