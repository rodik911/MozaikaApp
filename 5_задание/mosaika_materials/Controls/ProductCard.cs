using System.Drawing;
using System.Windows.Forms;
using MozaikaApp.Models;

namespace MozaikaApp.Controls
{
    public class ProductCard : UserControl
    {
        private Product product;

        public ProductCard(Product product)
        {
            this.product = product;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.BackColor = ColorTranslator.FromHtml("#ABCFCE");
            this.Size = new Size(320, 160);
            this.Padding = new Padding(10);
            this.Margin = new Padding(10);

            Label lblName = new Label()
            {
                Text = product.Name,
                ForeColor = ColorTranslator.FromHtml("#546F94"),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 10)
            };

            Label lblType = new Label()
            {
                Text = $"Тип: {product.Type}",
                Location = new Point(10, 40),
                AutoSize = true
            };

            Label lblDesc = new Label()
            {
                Text = product.Description,
                Location = new Point(10, 60),
                Size = new Size(300, 40)
            };

            Label lblSize = new Label()
            {
                Text = $"Размер: {product.Length} x {product.Width} x {product.Height}",
                Location = new Point(10, 105),
                AutoSize = true
            };

            Label lblWeight = new Label()
            {
                Text = $"Вес (нетто): {product.NetWeight} кг, Вес (брутто): {product.GrossWeight} кг",
                Location = new Point(10, 125),
                AutoSize = true
            };

            this.Controls.AddRange(new Control[] { lblName, lblType, lblDesc, lblSize, lblWeight });
        }
    }
}
