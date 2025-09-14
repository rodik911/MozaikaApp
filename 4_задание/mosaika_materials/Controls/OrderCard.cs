using System;
using System.Drawing;
using System.Windows.Forms;
using MozaikaApp.Models;
using mosaika_materials;
using mosaika_materials.Views;

namespace mosaika_materials.Controls
{
    public class OrderCard : UserControl
    {
        private Order order;

        public OrderCard(Order order)
        {
            this.order = order;
            Setup();
            this.Click += Card_Click;
            foreach (Control ctrl in Controls)
            {
                ctrl.Click += Card_Click; // чтобы клик срабатывал и на вникнутых элементах
            }
        }

        public void Card_Click(object sender, EventArgs e)
        {
            // Открываем форму с детальной информацией
            var detailForm = new Views.OrderDetailForm(order);
            if (detailForm.ShowDialog() == DialogResult.OK)
            {

                Controls.Clear();
                Setup();
            }
        }

        private void Setup()
        {
            this.BackColor = ColorTranslator.FromHtml("#ABCFCE");
            this.Size = new Size(350, 140);
            this.Padding = new Padding(10);
            this.Margin = new Padding(10);

            var lblOrderId = new Label()
            {
                Text = $"Заявка №{order.Id}",
                ForeColor = ColorTranslator.FromHtml("#546F94"),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };

            var lblStatus = new Label()
            {
                Text = $"Статус: {order.Status}",
                Location = new Point(10, 40),
                AutoSize = true
            };

            var lblDate = new Label()
            {
                Text = $"Дата: {order.OrderDate.ToShortDateString()}",
                Location = new Point(10, 65),
                AutoSize = true
            };

            var lblQuantity = new Label()
            {
                Text = $"Количество: {order.Quantity}",
                Location = new Point(10, 90),
                AutoSize = true
            };

            var lblCost = new Label()
            {
                Text = $"Стоимость: {order.Cost:F2} руб.",
                Location = new Point(120, 90),
                AutoSize = true
            };

            this.Controls.AddRange(new Control[] { lblOrderId, lblStatus, lblDate, lblQuantity, lblCost });
        }
    }
}
