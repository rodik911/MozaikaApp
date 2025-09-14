using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using MozaikaApp.Models;

namespace MozaikaApp.DataAccess
{
    public static class SupplierRepository
    {
        private static string connectionString = @"Data Source=laptop-8e68fnil;Initial Catalog=Мозаика;Integrated Security=True";

        public static List<Supplier> GetAll()
        {
            var list = new List<Supplier>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT id_поставщика, тип, наименование, юр_адрес, ИНН, ФИО_директора, телефон, email, качество, прекращение_работы 
                    FROM поставщики", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Supplier()
                        {
                            Id = reader.GetInt32(0),
                            Type = reader.IsDBNull(1) ? "" : reader.GetString(1),
                            Name = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            LegalAddress = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            INN = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            DirectorName = reader.IsDBNull(5) ? "" : reader.GetString(5),
                            Phone = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            Email = reader.IsDBNull(7) ? "" : reader.GetString(7),
                            Quality = reader.IsDBNull(8) ? "" : reader.GetString(8),
                            StopDate = reader.IsDBNull(9) ? (DateTime?)null : reader.GetDateTime(9)
                        });
                    }
                }
            }
            return list;
        }
    }
}
