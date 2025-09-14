using System.Collections.Generic;
using System.Data.SqlClient;
using MozaikaApp.Models;

namespace MozaikaApp.DataAccess
{
    public static class ManagerRepository
    {
        private static string connectionString = @"Data Source=laptop-8e68fnil;Initial Catalog=Мозаика;Integrated Security=True";

        public static List<Manager> GetAll()
        {
            var list = new List<Manager>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT id_менеджера, id_сотрудника FROM менеджеры", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Manager()
                        {
                            Id = reader.GetInt32(0),
                            EmployeeId = reader.GetInt32(1)
                        });
                    }
                }
            }
            return list;
        }

        public static void Add(Manager manager)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    INSERT INTO менеджеры (id_сотрудника)
                    VALUES (@Id);
                    SELECT CAST(scope_identity() AS int)", conn);
                
                cmd.Parameters.AddWithValue("@Id", manager.EmployeeId);
                var newId = (int)cmd.ExecuteScalar();


            }

        }

        public static void Update(Manager manager)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Обновляем основную информацию о материале
                        var cmdUpdateMaterial = new SqlCommand(@"
                                UPDATE менеджеры
                                SET id_сотрудника = @EmployeeId
                                WHERE id_менеджера = @Id", conn, transaction);

                        
                        cmdUpdateMaterial.Parameters.AddWithValue("@Id", manager.Id);
                        cmdUpdateMaterial.Parameters.AddWithValue("@EmployeeId", manager.EmployeeId);

                        cmdUpdateMaterial.ExecuteNonQuery();


                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }

            }

        }


        public static void Delete(int id)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd_ = new SqlCommand("DELETE FROM менеджеры WHERE id_менеджера = @Id", conn);
                cmd_.Parameters.AddWithValue("@Id", id);
                cmd_.ExecuteNonQuery();
                



            }

        }
    }
}
