using System;
using System.Windows.Forms;
using MozaikaApp.Models;
using MozaikaApp.DataAccess;
using Employee = MozaikaApp.Models.Employee;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace mosaika_materials.Views
{
    
    public partial class EmployeeDetailForm : Form
    {
        private Employee emp;
        private TextBox txtFullName, txtPassportSeries, txtPassportNumber, txtPhone, txtEmail, txtBank, txtHealthStatus;
        private CheckBox CheckHasFamily;
        private DateTimePicker dtpBirthDate;

        private Button btnSave, btnDelete, btnCancel;
        public EmployeeDetailForm(Employee employee)
        {
            emp = employee;
            InitializeComponent_();
            LoadData();
        }
        private void InitializeComponent_()
        {
            this.Text = "Добавить сотрудника";
            this.Size = new System.Drawing.Size(400, 400);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblFullName = new Label() { Text = "ФИО:", Left = 10, Top = 20 };
            txtFullName = new TextBox() { Left = 120, Top = 20, Width = 250 };

            Label lblBirthDate = new Label() { Text = "Дата рождения:", Left = 10, Top = 60 };
            dtpBirthDate = new DateTimePicker() { Left = 120, Top = 60, Width = 250 };

            Label lblPassportSeries = new Label() { Text = "Серия паспорта:", Left = 10, Top = 100 };
            txtPassportSeries = new TextBox() { Left = 120, Top = 100, Width = 250 };

            Label lblPassportNumber = new Label() { Text = "Номер паспорта:", Left = 10, Top = 140 };
            txtPassportNumber = new TextBox() { Left = 120, Top = 140, Width = 250, Height = 60 };

            Label lblPhone = new Label() { Text = "Номер телефона:", Left = 10, Top = 210 };
            txtPhone = new TextBox() { Left = 120, Top = 210, Width = 250 };

            Label lblEmail = new Label() { Text = "Email:", Left = 10, Top = 250 };
            txtEmail = new TextBox() { Left = 120, Top = 250, Width = 250 };

            Label lblBank = new Label() { Text = "Банк:", Left = 10, Top = 290 };
            txtBank = new TextBox() { Left = 120, Top = 290, Width = 250 };

            Label lblHasFamily = new Label() { Text = "Наличие семьи:", Left = 10, Top = 290 };
            CheckHasFamily = new CheckBox() { Left = 120, Top = 290 };

            Label lblHealthStatus = new Label() { Text = "Состояние здоровья:", Left = 10, Top = 290 };
            txtHealthStatus = new TextBox() { Left = 120, Top = 290, Width = 250 };

            btnSave = new Button() { Text = "Сохранить", Left = 80, Width = 100, Top = 330 };
            btnSave.Click += BtnSave_Click;

            btnDelete = new Button() { Text = "Удалить", Width = 100, Left = 150, Top = 390 };
            btnDelete.Click += BtnDelete_Click;

            btnCancel = new Button() { Text = "Отмена", Left = 200, Width = 100, Top = 330 };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[]
           {
               lblFullName, txtFullName,
                lblBirthDate, dtpBirthDate,
                lblPassportSeries, txtPassportSeries,
                lblPassportNumber, txtPassportNumber,
                lblPhone, txtPhone,
                lblEmail, txtEmail,
                lblBank, txtBank,
                lblHasFamily, CheckHasFamily,
                lblHealthStatus, txtHealthStatus,
                btnSave, btnCancel
           });
        }
        private void LoadData()
        {
            txtFullName.Text = emp.FullName;
            dtpBirthDate.Value = emp.BirthDate;
            txtPassportSeries.Text = emp.PassportSeries;
            txtPassportNumber.Text = emp.PassportNumber;
            txtPhone.Text = emp.Phone;
            txtEmail.Text = emp.Email;
            txtBank.Text = emp.Bank;
            CheckHasFamily.Checked = emp.HasFamily;
            txtHealthStatus.Text = emp.HealthStatus;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!DateTime.TryParse(dtpBirthDate.Text, out DateTime birthDate) ||
                !bool.TryParse(CheckHasFamily.Text, out bool family))
            {
                MessageBox.Show("Заполните числовые поля корректно");
                return;
            }

            emp.FullName = txtFullName.Text;
            emp.BirthDate = birthDate;
            emp.PassportSeries = txtPassportSeries.Text;
            emp.PassportNumber = txtPassportNumber.Text;
            emp.Phone = txtPhone.Text;
            emp.Email = txtEmail.Text;
            emp.Bank = txtBank.Text;
            emp.HasFamily = family;
            emp.HealthStatus = txtHealthStatus.Text;

            EmployeeRepository.Update(emp);

            MessageBox.Show("Данные сохранены", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить сотрудника?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                EmployeeRepository.Delete(emp.Id);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

    }
}
