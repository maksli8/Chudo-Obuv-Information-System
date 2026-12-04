using Microsoft.Data.SqlClient;
using ObuvCompanyApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace ObuvCompanyApp.Data
{
    public class ProductRepository
    {
        public async Task<List<Product>> GetProductsAsync()
        {
            var products = new List<Product>();

            const string sql = @"
                SELECT
                    v.Артикул,
                    v.Наименование,
                    v.Категория,
                    v.Производитель,
                    v.Состав,
                    v.Фото,
                    v.Цена,
                    v.СкидкаДляКаталога,
                    v.ЦенаСоСкидкой,
                    v.ОбщееКоличество,
                    t.ИмяФайлаФото
                FROM dbo.vw_КаталогОбуви AS v
                LEFT JOIN dbo.Товары AS t ON t.Артикул = v.Артикул
                ORDER BY v.Наименование;";

            await using var connection = Database.CreateConnection();
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var product = new Product
                {
                    Article = reader.GetString(0),
                    Name = reader.GetString(1),
                    Category = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Manufacturer = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Composition = reader.IsDBNull(4)
                        ? "Не указан"
                        : reader.GetString(4),

                    Price = reader.GetDecimal(6),
                    Discount = reader.GetInt32(7),
                    DiscountedPrice = reader.GetDecimal(8),
                    TotalQuantity = reader.GetInt32(9)
                };

                // Сначала пробуем фото из базы. Если его нет — файл из Resources.
                BitmapImage? photo = null;

                if (!reader.IsDBNull(5))
                {
                    byte[] imageBytes = (byte[])reader.GetValue(5);
                    photo = LoadImage(imageBytes);
                }

                if (photo == null && !reader.IsDBNull(10))
                {
                    string fileName = reader.GetString(10);
                    photo = LoadResourceImage(fileName);
                }

                product.Photo = photo ?? LoadPlaceholder();
                products.Add(product);
            }

            return products;
        }

        private static BitmapImage? LoadImage(byte[] bytes)
        {
            try
            {
                using var stream = new MemoryStream(bytes);

                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = stream;
                image.EndInit();
                image.Freeze();

                return image;
            }
            catch
            {
                return null;
            }
        }

        private static BitmapImage? LoadResourceImage(string fileName)
        {
            try
            {
                // Защита: из БД разрешено брать только имя файла, без путей.
                fileName = Path.GetFileName(fileName);

                var uri = new Uri(
                    $"pack://application:,,,/Resources/{Uri.EscapeDataString(fileName)}",
                    UriKind.Absolute);

                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = uri;
                image.EndInit();
                image.Freeze();

                return image;
            }
            catch
            {
                return null;
            }
        }

        private static BitmapImage? LoadPlaceholder()
        {
            try
            {
                var image = new BitmapImage();

                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = new Uri(
                    "pack://application:,,,/Resources/picture.png",
                    UriKind.Absolute);
                image.EndInit();
                image.Freeze();

                return image;
            }
            catch
            {
                return null;
            }
        }
    }
}
