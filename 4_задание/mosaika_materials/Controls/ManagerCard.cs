using System;
using System.Drawing;
using System.Windows.Forms;
using MozaikaApp.Models;

namespace MozaikaApp.Controls
{
    public class ManagerCard : UserControl
    {
        private Manager man;

        public ManagerCard(Manager manager)
        {
            this.man = manager;
            Setup();
            this.Click += MamagerCard_Click;
            foreach (Control ctrl in Controls)
            {
                ctrl.Click += MamagerCard_Click; // чтобы клик срабатывал и на вникнутых элементах
            }
        }

        public void MamagerCard_Click(object sender, EventArgs e)
        {
            // Открываем форму с детальной информацией
            var detailForm = new Views.ManagerDetailForm(man);
            if (detailForm.ShowDialog() == DialogResult.OK)
            {

                Controls.Clear();
                Setup();
            }
        }

        private void Setup()
        {
            this.BackColor = ColorTranslator.FromHtml("#ABCFCE");
            this.Size = new Size(300, 120);
            this.Padding = new Padding(10);
            this.Margin = new Padding(10);

            var lblName = new Label()
            {
                Text = man.EmployeeInfo?.FullName ?? "Менеджер",
                ForeColor = ColorTranslator.FromHtml("#546F94"),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 10)
            };

            var lblEmployeeId = new Label()
            {
                Text = $"ID сотрудника: {man.EmployeeId}",
                Location = new Point(10, 40),
                AutoSize = true
            };

            this.Controls.AddRange(new Control[] { lblName, lblEmployeeId });
        }
    }
}
