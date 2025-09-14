using System;
using System.Drawing;
using System.Windows.Forms;
using MozaikaApp.Views;
using static System.Net.Mime.MediaTypeNames;

namespace MozaikaApp
{
    public partial class MainForm : Form
    {
        private Panel panel2;
        String role;
        public MainForm(String role)
        {
            this.role = role;
            InitializeComponent();
            if (role == "партнер")
            {
                button1.Visible = false;
                button2.Visible = true;
                button3.Visible = false;
                button4.Visible = false;
                button5.Visible = false;
                button6.Visible = true;
                button7.Visible = false;
                button8.Visible = false;
            }
            else
            {
                button1.Visible = true;
                button2.Visible = true;
                button3.Visible = true;
                button4.Visible = true;
                button5.Visible = true;
                button6.Visible = true;
                button7.Visible = true;
                button8.Visible = true;
            }
        }

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            panel2.Controls.Clear();

            UserControl uc = null;
            switch (btn.Text)
            {
                case "материалы":
                    uc = new MaterialsControl();
                    break;
                case "продукция":
                    uc = new ProductsControl();
                    break;
                case "партнеры":
                    uc = new PartnersControl();
                    break;
                case "сотрудники":
                    uc = new EmployeesControl();
                    break;
                case "менеджеры":
                    uc = new ManagersControl();
                    break;
                case "заявки":
                    uc = new OrdersControl();
                    break;
                case "поставщики":
                    uc = new SuppliersControl();
                    break;
                case "кадры":
                    uc = new StaffsControl();
                    break;
                default:
                    uc = null;
                    break;
            }


            if (uc != null)
            {
                uc.Dock = DockStyle.Fill;
                panel2.Controls.Add(uc);
            }
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            DialogResult = DialogResult.OK;
        }
    }
}
