using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MozaikaApp.Controls;
using MozaikaApp.DataAccess;
using MozaikaApp.Models;
using System.Drawing;

namespace MozaikaApp.Views
{
    public class MaterialsControl : UserControl
    {
        private FlowLayoutPanel flowPanel;
        private Button btnAddMaterial;

        public MaterialsControl()
        {
            Initialize();
            LoadData();
        }

        private void Initialize()
        {
            this.Dock = DockStyle.Fill;

            btnAddMaterial = new Button()
            {
                Text = "Добавить материал",
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = ColorTranslator.FromHtml("#546F94"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnAddMaterial.FlatAppearance.BorderSize = 0;
            btnAddMaterial.Click += BtnAddMaterial_Click;

            flowPanel = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            this.Controls.Add(flowPanel);
            this.Controls.Add(btnAddMaterial);
        }

        public void LoadData()
        {
            var materials = MaterialRepository.GetAll();
            flowPanel.Controls.Clear();

            foreach (var mat in materials)
            {
                var card = new MaterialCard(mat);
                flowPanel.Controls.Add(card);
            }
        }

        private void BtnAddMaterial_Click(object sender, EventArgs e)
        {
            // Создаем и показываем форму добавления материала
            using (var addForm = new AddMaterialForm())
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
