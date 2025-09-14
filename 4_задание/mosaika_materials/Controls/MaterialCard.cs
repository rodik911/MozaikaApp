using System;
using System.Drawing;
using System.Windows.Forms;
using mosaika_materials;
using MozaikaApp.Models;
using MozaikaApp.DataAccess;
using Material = MozaikaApp.Models.Material;
using MozaikaApp.Views;

namespace MozaikaApp.Controls
{
    public class MaterialCard : UserControl
    {
        private Material mat;

        
        public MaterialCard(Material material)
        {
            this.mat = material;
            Setup();
            this.Click += MaterialCard_Click;
            foreach (Control ctrl in Controls)
            {
                ctrl.Click += MaterialCard_Click; // чтобы клик срабатывал и на вникнутых элементах
            }
        }

        public void MaterialCard_Click(object sender, EventArgs e)
        {
            // Открываем форму с детальной информацией
            var detailForm = new Views.MaterialDetailForm(mat);
            if (detailForm.ShowDialog() == DialogResult.OK )
            {

                Controls.Clear();
                Setup();
            }
        }

        private void Setup()
        {
            this.BackColor = ColorTranslator.FromHtml("#ABCFCE");
            this.Size = new Size(300, 150);
            this.Margin = new Padding(10);
            this.Padding = new Padding(10);

            var lblName = new Label()
            {
                Text = mat.Name,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#546F94"),
                Location = new Point(10, 10),
                AutoSize = true
            };
            var lblDesc = new Label()
            {
                Text = mat.Description,
                Location = new Point(10, 40),
                Size = new Size(280, 40),
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9)
            };
            var lblStock = new Label()
            {
                Text = $"На складе: {mat.StockQuantity} {mat.Unit}",
                Location = new Point(10, 85),
                AutoSize = true
            };
            var lblMinOrder = new Label()
            {
                Location = new Point(10, 105),
                Size = new Size(280, 40),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Black,
                Text = mat.PurchaseAmount > 0
                    ? $"Мин. партия: {mat.PurchaseAmount} {mat.Unit}\nСтоимость: {mat.CalculateMinBatchCost():F2} руб."
                    : "Мин. запас в наличии"
            };

            Controls.AddRange(new Control[] { lblName, lblDesc, lblStock, lblMinOrder });
        }
    }
}
