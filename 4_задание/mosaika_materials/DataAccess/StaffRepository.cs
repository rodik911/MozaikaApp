using System.Collections.Generic;
using System.Data.SqlClient;
using MozaikaApp.Models;

namespace MozaikaApp.DataAccess
{
    public static class StaffRepository
    {
        private static string connectionString = @"Data Source=laptop-8e68fnil;Initial Catalog=Мозаика;Integrated Security=True";

        public static List<Staff> GetAll()
        {
            var list = new List<Staff>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT id_кадра, наименование, допуск, id_сотрудника 
                    FROM кадры", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Staff()
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.IsDBNull(1) ? "" : reader.GetString(1),
                            Admission = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            EmployeeId = reader.GetInt32(3)
                        });
                    }
                }
            }
            return list;
        }
    }
}
