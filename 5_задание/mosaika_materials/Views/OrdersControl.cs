using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MozaikaApp.Controls;
using MozaikaApp.DataAccess;
using MozaikaApp.Models;
using System.Drawing;
using mosaika_materials.Views;
using mosaika_materials.Controls;

namespace MozaikaApp.Views
{
    public class OrdersControl : UserControl
    {
        private FlowLayoutPanel flowPanel;
        private Button btnAdd;

        public OrdersControl()
        {
            Initialize();
            LoadData();
        }

        private void Initialize()
        {
            this.Dock = DockStyle.Fill;

            btnAdd = new Button()
            {
                Text = "Добавить заявку",
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = ColorTranslator.FromHtml("#546F94"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            flowPanel = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(10)
            };
            Controls.Add(flowPanel);
            this.Controls.Add(btnAdd);
        }

        private void LoadData()
        {
            var orders = OrderRepository.GetAll();
            flowPanel.Controls.Clear();

            foreach (var order in orders)
            {
                var card = new OrderCard(order);
                flowPanel.Controls.Add(card);
            }
        }


        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Создаем и показываем форму добавления материала
            using (var addForm = new AddOrdersForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    // После добавления обновляем список
                    LoadData();
                }
            }
        }
    }
}
