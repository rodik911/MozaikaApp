using System.Collections.Generic;
using System.Data.SqlClient;
using MozaikaApp.Models;

namespace MozaikaApp.DataAccess
{
    public static class ProductRepository
    {
        private static string connectionString = @"Data Source=laptop-8e68fnil;Initial Catalog=Мозаика;Integrated Security=True";

        public static List<Product> GetAll()
        {
            var list = new List<Product>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT id_продукции, артикул, тип, наименование, описание,
                    длина, высота, ширина, вес_нетто, вес_брутто,
                    изображение, сертификат_качества, номер_стандарта,
                    время_изготовления, CAST(себестоимость AS decimal(18,2)),
                    номер_цеха, трудозатраты FROM продукции", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Product()
                        {
                            Id = reader.GetInt32(0),
                            Article = reader.IsDBNull(1) ? "" : reader.GetString(1),
                            Type = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Name = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Description = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            Length = reader.IsDBNull(5) ? 0 : (float)reader.GetDouble(5),
                            Height = reader.IsDBNull(6) ? 0 : (float)reader.GetDouble(6),
                            Width = reader.IsDBNull(7) ? 0 : (float)reader.GetDouble(7),
                            NetWeight = reader.IsDBNull(8) ? 0 : (float)reader.GetDouble(8),
                            GrossWeight = reader.IsDBNull(9) ? 0 : (float)reader.GetDouble(9),
                            Image = reader.IsDBNull(10) ? "" : reader.GetString(10),
                            QualityCertificate = reader.IsDBNull(11) ? "" : reader.GetString(11),
                            StandardNumber = reader.IsDBNull(12) ? "" : reader.GetString(12),
                            ProductionTime = reader.IsDBNull(13) ? 0 : reader.GetInt32(13),
                            CostPrice = reader.IsDBNull(14) ? 0 : reader.GetDecimal(14),
                            WorkshopNumber = reader.IsDBNull(15) ? 0 : reader.GetInt32(15),
                            LaborIntensity = reader.IsDBNull(16) ? 0 : (float)reader.GetDouble(16)
                        });
                    }
                }
            }
            return list;
        }
    }
}
