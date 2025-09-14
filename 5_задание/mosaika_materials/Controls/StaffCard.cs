using System.Drawing;
using System.Windows.Forms;
using MozaikaApp.Models;

namespace MozaikaApp.Controls
{
    public class StaffCard : UserControl
    {
        private Staff staff;

        public StaffCard(Staff staff)
        {
            this.staff = staff;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.BackColor = ColorTranslator.FromHtml("#ABCFCE");
            this.Size = new Size(300, 120);
            this.Padding = new Padding(10);
            this.Margin = new Padding(10);

            Label lblName = new Label()
            {
                Text = staff.Name,
                ForeColor = ColorTranslator.FromHtml("#546F94"),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 10)
            };

            Label lblAdmission = new Label()
            {
                Text = $"Допуск: {staff.Admission}",
                Location = new Point(10, 40),
                AutoSize = true
            };

            this.Controls.AddRange(new Control[] { lblName, lblAdmission });
        }
    }
}
