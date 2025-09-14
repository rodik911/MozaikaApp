using System.Windows.Forms;
using MozaikaApp.DataAccess;
using MozaikaApp.Controls;
using System.Drawing;
using System;
using mosaika_materials.Views;

namespace MozaikaApp.Views
{
    public class EmployeesControl : UserControl
    {
        private FlowLayoutPanel flowPanel;
        private Button btnAdd;

        public EmployeesControl()
        {
            Initialize();
            LoadData();
        }

        private void Initialize()
        {
            this.Dock = DockStyle.Fill;

            btnAdd = new Button()
            {
                Text = "Добавить сотрудника",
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
            var employees = EmployeeRepository.GetAll();
            flowPanel.Controls.Clear();

            foreach (var employee in employees)
            {
                var card = new EmployeeCard(employee);
                flowPanel.Controls.Add(card);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Создаем и показываем форму добавления материала
            using (var addForm = new AddEmployeesForm())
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
