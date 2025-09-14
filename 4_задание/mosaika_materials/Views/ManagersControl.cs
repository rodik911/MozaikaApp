using System.Windows.Forms;
using MozaikaApp.DataAccess;
using MozaikaApp.Controls;
using System.Drawing;
using System;

namespace MozaikaApp.Views
{
    public class ManagersControl : UserControl
    {
        private FlowLayoutPanel flowPanel;
        private Button btnAddManager;

        public ManagersControl()
        {
            Initialize();
            LoadData();
        }

        private void Initialize()
        {
            this.Dock = DockStyle.Fill;

            btnAddManager = new Button()
            {
                Text = "Добавить менеджера",
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = ColorTranslator.FromHtml("#546F94"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnAddManager.FlatAppearance.BorderSize = 0;
            btnAddManager.Click += btnAddManager_Click;
            flowPanel = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White
            };
            this.Controls.Add(flowPanel);
            this.Controls.Add(btnAddManager);
        }

        private void LoadData()
        {
            var managers = ManagerRepository.GetAll();
            flowPanel.Controls.Clear();

            foreach (var manager in managers)
            {
                var card = new ManagerCard(manager);
                flowPanel.Controls.Add(card);
            }
        }

        private void btnAddManager_Click(object sender, EventArgs e)
        {
            // Создаем и показываем форму добавления материала
            using (var addForm = new AddManagerForm())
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
