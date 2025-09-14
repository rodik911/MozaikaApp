using System.Collections.Generic;
using System.Data.SqlClient;
using MozaikaApp.Models;
using System;


namespace MozaikaApp.DataAccess
{
    public static class MaterialRepository
    {
        private static string connectionString = @"Data Source=laptop-8e68fnil;Initial Catalog=Мозаика;Integrated Security=True";

        public static List<Material> GetAll()
        {
            var list = new List<Material>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT m.id_материала, m.тип, m.наименование, m.ед_измерения, m.описание, CAST(m.стоимость AS decimal(18,2)),
                           ISNULL(s.кол_во,0), ISNULL(s.мин_колво,0), ISNULL(s.резерв,0)
                    FROM материалы m
                    LEFT JOIN склад_материалов s ON m.id_материала = s.id_материала", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Material()
                        {
                            Id = reader.GetInt32(0),
                            Type = reader.IsDBNull(1) ? "" : reader.GetString(1),
                            Name = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Unit = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Description = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            Cost = reader.GetDecimal(5),
                            StockQuantity = reader.GetInt32(6),
                            MinQuantity = reader.GetInt32(7),
                            Reserv = reader.GetInt32(8)
                        });
                    }
                }
            }
            return list;
        }
        public static void Add(Material material)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    INSERT INTO материалы (наименование, тип, ед_измерения, описание, стоимость)
                    VALUES (@Name, @Type, @Unit, @Description, @Cost);
                    SELECT CAST(scope_identity() AS int)", conn);
                cmd.Parameters.AddWithValue("@Name", material.Name);
                cmd.Parameters.AddWithValue("@Type", material.Type);
                cmd.Parameters.AddWithValue("@Unit", material.Unit);
                cmd.Parameters.AddWithValue("@Description", material.Description);
                cmd.Parameters.AddWithValue("@Cost", material.Cost);
                var newId = (int)cmd.ExecuteScalar();

                var cmdAddStock = new SqlCommand(@"
                                INSERT INTO склад_материалов (id_материала, кол_во, резерв, мин_колво)
                                VALUES (@Id, @Quantity, @Reserv, @MinQuantity);                                
                                SELECT CAST(scope_identity() AS int)", conn);

                cmdAddStock.Parameters.AddWithValue("@Quantity", material.StockQuantity);
                cmdAddStock.Parameters.AddWithValue("@Id", newId);
                cmdAddStock.Parameters.AddWithValue("@MinQuantity", material.MinQuantity);
                cmdAddStock.Parameters.AddWithValue("@Reserv", material.Reserv);
                var newId_ = (int)cmdAddStock.ExecuteScalar();

            }

        }

        public static void Update(Material material)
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
                                UPDATE материалы
                                SET наименование = @Name,
                                    тип = @Type,
                                    ед_измерения = @Unit,
                                    описание = @Description,
                                    стоимость = @Cost
                                WHERE id_материала = @Id", conn, transaction);

                        cmdUpdateMaterial.Parameters.AddWithValue("@Name", material.Name);
                        cmdUpdateMaterial.Parameters.AddWithValue("@Type", material.Type);
                        cmdUpdateMaterial.Parameters.AddWithValue("@Unit", material.Unit);
                        cmdUpdateMaterial.Parameters.AddWithValue("@Description", material.Description);
                        cmdUpdateMaterial.Parameters.AddWithValue("@Cost", material.Cost);
                        cmdUpdateMaterial.Parameters.AddWithValue("@Id", material.Id);

                        cmdUpdateMaterial.ExecuteNonQuery();

                        // Обновляем количество материала на складе
                        var cmdUpdateStock = new SqlCommand(@"
                                UPDATE склад_материалов
                                SET кол_во = @Quantity,
                                    мин_колво = @MinQuantity,
                                    резерв = @Reserv
                                WHERE id_материала = @Id", conn, transaction);

                        cmdUpdateStock.Parameters.AddWithValue("@Quantity", material.StockQuantity);
                        cmdUpdateStock.Parameters.AddWithValue("@Id", material.Id);
                        cmdUpdateStock.Parameters.AddWithValue("@MinQuantity", material.MinQuantity);
                        cmdUpdateStock.Parameters.AddWithValue("@Reserv", material.Reserv);

                        cmdUpdateStock.ExecuteNonQuery();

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
                var cmd_ = new SqlCommand("DELETE FROM склад_материалов WHERE id_материала = @Id", conn);
                cmd_.Parameters.AddWithValue("@Id", id);
                cmd_.ExecuteNonQuery();
                var cmd = new SqlCommand("DELETE FROM материалы WHERE id_материала = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();

                

            }
                
        }


    }

}

