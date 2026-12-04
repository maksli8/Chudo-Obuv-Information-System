
BEGIN TRANSACTION;

UPDATE t
SET t.КоличествоНаСкладе = ISNULL(s.СуммаОстатков, 0)
FROM dbo.Товары AS t
OUTER APPLY
(
    SELECT SUM(o.Количество) AS СуммаОстатков
    FROM dbo.Остатки AS o
    WHERE o.Артикул = t.Артикул
) AS s
WHERE ISNULL(t.КоличествоНаСкладе, 0)
      <> ISNULL(s.СуммаОстатков, 0);

-- Проверяем, остались ли расхождения
SELECT
    t.Артикул,
    t.Наименование,
    t.КоличествоНаСкладе AS ОбщийОстаток,
    ISNULL(SUM(o.Количество), 0) AS СуммаПоРазмерaм
FROM dbo.Товары AS t
LEFT JOIN dbo.Остатки AS o
    ON o.Артикул = t.Артикул
GROUP BY
    t.Артикул,
    t.Наименование,
    t.КоличествоНаСкладе
HAVING t.КоличествоНаСкладе <> ISNULL(SUM(o.Количество), 0);

COMMIT TRANSACTION;
