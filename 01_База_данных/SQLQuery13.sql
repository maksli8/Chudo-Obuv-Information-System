USE MyDatabase;
GO

SELECT
    COUNT(*) AS ВсегоОстатков,
    COUNT(DISTINCT Артикул) AS КоличествоАртикулов,
    MIN(Количество) AS МинимальныйОстаток,
    MAX(Количество) AS МаксимальныйОстаток
FROM dbo.Остатки;

SELECT TOP 20 *
FROM dbo.Остатки
ORDER BY Артикул, IDРазмер;