using System;
using System.Drawing;
using System.Windows.Forms;
using MozaikaApp.Models;

namespace MozaikaApp.Controls
{
    public class SupplierCard : UserControl
    {
        private Supplier supplier;

        public SupplierCard(Supplier supplier)
        {
            this.supplier = supplier;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.BackColor = ColorTranslator.FromHtml("#ABCFCE");
            this.Size = new Size(320, 140);
            this.Padding = new Padding(10);
            this.Margin = new Padding(10);

            Label lblName = new Label()
            {
                Text = supplier.Name,
                ForeColor = ColorTranslator.FromHtml("#546F94"),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 10)
            };

            Label lblType = new Label()
            {
                Text = $"Тип: {supplier.Type}",
                Location = new Point(10, 40),
                AutoSize = true
            };

            Label lblContact = new Label()
            {
                Text = $"Телефон: {supplier.Phone}, Email: {supplier.Email}",
                Location = new Point(10, 65),
                Size = new Size(300, 30)
            };

            Label lblQuality = new Label()
            {
                Text = $"Качество: {supplier.Quality}",
                Location = new Point(10, 95),
                Size = new Size(300, 30)
            };

            this.Controls.AddRange(new Control[] { lblName, lblType, lblContact, lblQuality });
        }
    }
}
