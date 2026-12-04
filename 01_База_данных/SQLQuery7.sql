SELECT
    COUNT(*) AS ВсегоТоваров,
    COUNT(Фото) AS ТоваровСФото
FROM dbo.Товары;