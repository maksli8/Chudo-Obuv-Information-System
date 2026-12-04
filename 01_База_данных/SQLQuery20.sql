SELECT TOP 10
    IDЗаказа,
    IDКлиента,
    ДатаЗаказа
FROM dbo.Заказы
ORDER BY IDЗаказа DESC;