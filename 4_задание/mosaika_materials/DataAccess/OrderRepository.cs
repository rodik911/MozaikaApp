using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using MozaikaApp.Models;
using System.Windows.Forms;


namespace MozaikaApp.DataAccess
{
    public static class OrderRepository
    {
        private static string connectionString = @"Data Source=laptop-8e68fnil;Initial Catalog=Мозаика;Integrated Security=True";

        public static List<Order> GetAll()
        {
            var list = new List<Order>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT id_заявки, id_партнера, id_менеджера, дата_заявки, id_продукции, количество, срок_изготовления, стоимость, статус, тип_доставки 
                    FROM заявки", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Order()
                        {
                            Id = reader.GetInt32(0),
                            PartnerId = reader.GetInt32(1),
                            ManagerId = reader.GetInt32(2),
                            OrderDate = reader.GetDateTime(3),
                            ProductId = reader.GetInt32(4),
                            Quantity = reader.GetInt32(5),
                            ProductionTime = reader.GetInt32(6),
                            Cost = reader.GetInt32(7),
                            Status = reader.IsDBNull(8) ? "" : reader.GetString(8),
                            DeliveryType = reader.IsDBNull(9) ? "" : reader.GetString(9)
                        });
                    }
                }
            }
            return list;
        }

        public static void Add(Order order)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    INSERT INTO заявки (id_партнера, id_менеджера, дата_заявки, id_продукции, количество, срок_изготовления, стоимость, статус, тип_доставки)
                    VALUES (@PartnerId, @ManagerId, @OrderDate, @ProductId, @Quantity, @ProductionTime  , @Cost , @Status , @DeliveryType);
                    SELECT CAST(scope_identity() AS int)", conn);
                cmd.Parameters.AddWithValue("@PartnerId", order.PartnerId);
                cmd.Parameters.AddWithValue("@ManagerId", order.ManagerId);
                cmd.Parameters.AddWithValue("@OrderDate", order.OrderDate);
                cmd.Parameters.AddWithValue("@ProductId", order.ProductId);
                cmd.Parameters.AddWithValue("@Quantity", order.Quantity);
                cmd.Parameters.AddWithValue("@ProductionTime", order.ProductionTime);
                cmd.Parameters.AddWithValue("@Cost", order.Cost);
                cmd.Parameters.AddWithValue("@Status", order.Status);
                cmd.Parameters.AddWithValue("@DeliveryType", order.DeliveryType);
                var newId = (int)cmd.ExecuteScalar();

                

            }

        }

        public static void Update(Order order)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        var cmd = new SqlCommand(@"
                                UPDATE заявки
                                SET 
                                    id_партнера = @PartnerId,      
                                    id_менеджера  = @ManagerId,
                                    дата_заявки = @OrderDate,
                                    id_продукции = @ProductId,
                                    количество = @Quantity,
                                    срок_изготовления = @ProductionTime,
                                    стоимость = @Cost,
                                    статус = @Status,
                                    тип_доставки = @DeliveryType
                                WHERE id_заявки = @Id", conn, transaction);

                        cmd.Parameters.AddWithValue("@PartnerId", order.PartnerId);
                        cmd.Parameters.AddWithValue("@ManagerId", order.ManagerId);
                        cmd.Parameters.AddWithValue("@OrderDate", order.OrderDate);
                        cmd.Parameters.AddWithValue("@ProductId", order.ProductId);
                        cmd.Parameters.AddWithValue("@Quantity", order.Quantity);
                        cmd.Parameters.AddWithValue("@ProductionTime", order.ProductionTime);
                        cmd.Parameters.AddWithValue("@Cost", order.Cost);
                        cmd.Parameters.AddWithValue("@Status", order.Status);
                        cmd.Parameters.AddWithValue("@DeliveryType", order.DeliveryType);
                        cmd.Parameters.AddWithValue("@Id", order.Id);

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
                var cmd_ = new SqlCommand("DELETE FROM заявки WHERE id_заявки = @Id", conn);
                cmd_.Parameters.AddWithValue("@Id", id);
                cmd_.ExecuteNonQuery();



            }

        }
    }
}
