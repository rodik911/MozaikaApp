using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using mosaika_materials;
using MozaikaApp.Models;

namespace MozaikaApp.DataAccess
{
    public static class EmployeeRepository
    {
        private static string connectionString = @"Data Source=laptop-8e68fnil;Initial Catalog=Мозаика;Integrated Security=True";

        public static List<Employee> GetAll()
        {
            var list = new List<Employee>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT id_сотрудника, ФИО, дата_рождения, серия_паспорта, номер_паспорта, телефон, email, банк, наличие_семьи, состояние_здоровья 
                    FROM сотрудники", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Employee()
                        {
                            Id = reader.GetInt32(0),
                            FullName = reader.IsDBNull(1) ? "" : reader.GetString(1),
                            BirthDate = reader.IsDBNull(2) ? DateTime.MinValue : reader.GetDateTime(2),
                            PassportSeries = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            PassportNumber = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            Phone = reader.IsDBNull(5) ? "" : reader.GetString(5),
                            Email = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            Bank = reader.IsDBNull(7) ? "" : reader.GetString(7),
                            HasFamily = reader.IsDBNull(8) ? false : reader.GetBoolean(8),
                            HealthStatus = reader.IsDBNull(9) ? "" : reader.GetString(9)
                        });
                    }
                }
            }
            return list;
        }
        public static void Add(Employee employee)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    INSERT INTO сотрудники (ФИО, дата_рождения, серия_паспорта, номер_паспорта, телефон, email, банк, наличие_семьи, состояние_здоровья)
                    VALUES (@FullName, @BirthDate, @PassportSeries, @PassportNumber, @Phone, @Email, @Bank, @HasFamily, @HealthStatus);
                    SELECT CAST(scope_identity() AS int)", conn);
                cmd.Parameters.AddWithValue("@FullName", employee.FullName);
                cmd.Parameters.AddWithValue("@BirthDate", employee.BirthDate);
                cmd.Parameters.AddWithValue("@PassportSeries", employee.PassportSeries);
                cmd.Parameters.AddWithValue("@PassportNumber", employee.PassportNumber);
                cmd.Parameters.AddWithValue("@Phone", employee.Phone);
                cmd.Parameters.AddWithValue("@Email", employee.Email);
                cmd.Parameters.AddWithValue("@Bank", employee.Bank);
                cmd.Parameters.AddWithValue("@HasFamily", employee.HasFamily);
                cmd.Parameters.AddWithValue("@HealthStatus", employee.HealthStatus);
                var newId = (int)cmd.ExecuteScalar();


            }

        }

        public static void Update(Employee employee)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Обновляем основную информацию о материале
                        var cmd = new SqlCommand(@"
                                UPDATE сотрудники
                                SET ФИО = @FullName,
                                    дата_рождения  = @BirthDate,    
                                    серия_паспорта = @PassportSeries,  
                                    номер_паспорта = @PassportNumber,   
                                    телефон = @Phone,          
                                    email  = @Email,             
                                    банк = @Bank,            
                                    наличие_семьи     = @HasFamily,
                                    состояние_здоровья = @HealthStatus,
                                WHERE id_сотрудника = @Id", conn, transaction);

                        cmd.Parameters.AddWithValue("@FullName", employee.FullName);
                        cmd.Parameters.AddWithValue("@BirthDate", employee.BirthDate);
                        cmd.Parameters.AddWithValue("@PassportSeries", employee.PassportSeries);
                        cmd.Parameters.AddWithValue("@PassportNumber", employee.PassportNumber);
                        cmd.Parameters.AddWithValue("@Phone", employee.Phone);
                        cmd.Parameters.AddWithValue("@Email", employee.Email);
                        cmd.Parameters.AddWithValue("@Bank", employee.Bank);
                        cmd.Parameters.AddWithValue("@HasFamily", employee.HasFamily);
                        cmd.Parameters.AddWithValue("@HealthStatus", employee.HealthStatus);
                        cmd.Parameters.AddWithValue("@Id", employee.Id);

                        cmd.ExecuteNonQuery();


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
                var cmd_ = new SqlCommand("DELETE FROM сотрудники WHERE id_сотрудника = @Id", conn);
                cmd_.Parameters.AddWithValue("@Id", id);
                cmd_.ExecuteNonQuery();



            }

        }


    }
}
