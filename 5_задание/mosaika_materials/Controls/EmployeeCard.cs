using System;
using System.Drawing;
using System.Windows.Forms;
using MozaikaApp.Models;
using mosaika_materials.Views;


namespace MozaikaApp.Controls
{
    public class EmployeeCard : UserControl
    {
        private Employee employee;

        public EmployeeCard(Employee employee)
        {
            this.employee = employee;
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
            var detailForm = new EmployeeDetailForm(employee);
            if (detailForm.ShowDialog() == DialogResult.OK)
            {

                Controls.Clear();
                Setup();
            }
        }
        private void Setup()
        {
            this.BackColor = ColorTranslator.FromHtml("#ABCFCE");
            this.Size = new Size(370, 140);
            this.Padding = new Padding(10);
            this.Margin = new Padding(10);

            var lblName = new Label()
            {
                Text = employee.FullName,
                ForeColor = ColorTranslator.FromHtml("#546F94"),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 10)
            };

            var lblBirthDate = new Label()
            {
                Text = $"Дата рождения: {employee.BirthDate.ToShortDateString()}",
                Location = new Point(10, 40),
                AutoSize = true
            };

            var lblPassport = new Label()
            {
                Text = $"Паспорт: {employee.PassportSeries} {employee.PassportNumber}",
                Location = new Point(10, 65),
                AutoSize = true
            };

            var lblContact = new Label()
            {
                Text = $"Телефон: {employee.Phone}, Email: {employee.Email}",
                Location = new Point(10, 90),
                Size = new Size(300, 40)
            };

            this.Controls.AddRange(new Control[] { lblName, lblBirthDate, lblPassport, lblContact });
        }
    }
}
