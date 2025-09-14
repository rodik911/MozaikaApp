using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MozaikaApp.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int PartnerId { get; set; }
        public int ManagerId { get; set; }
        public DateTime OrderDate { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int ProductionTime { get; set; }
        public decimal Cost { get; set; }
        public string Status { get; set; }
        public string DeliveryType { get; set; }
    }
}
