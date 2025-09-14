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
    public class Material
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }
        public int StockQuantity { get; set; }
        public int MinQuantity { get; set; }
        public int Reserv { get; set; }

        public decimal CalculateMinBatchCost()
        {
            int required = System.Math.Max(MinQuantity - StockQuantity, 0);
            decimal cost = required * Cost;
            return cost < 0 ? 0 : System.Math.Round(cost, 2);
        }

        public int PurchaseAmount => System.Math.Max(MinQuantity - StockQuantity, 0);
    }
}
