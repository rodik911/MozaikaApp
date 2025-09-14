using System;
using System.Windows.Forms;
using MozaikaApp.Models;
using MozaikaApp.DataAccess;
using System.Xml.Linq;
using System.Data;

namespace mosaika_materials.Views
{
    public partial class AddEmployeesForm : Form
    {
        private TextBox txtFullName, txtPassportSeries, txtPassportNumber, txtPhone, txtEmail, txtBank, txtHealthStatus;
        private CheckBox CheckHasFamily;
        private DateTimePicker dtpBirthDate;

        private Button btnSave, btnCancel;
        public AddEmployeesForm()
        {
            InitializeComponent_();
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

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация и добавление в БД
            if (!DateTime.TryParse(dtpBirthDate.Text, out DateTime birthDate) ||
                !bool.TryParse(CheckHasFamily.Text, out bool family))
            {
                MessageBox.Show("Заполните числовые поля корректно");
                return;
            }

            var employee = new Employee()
            {
                FullName = txtFullName.Text,
                BirthDate = birthDate,
                PassportSeries = txtPassportSeries.Text,
                PassportNumber = txtPassportNumber.Text,
                Phone = txtPhone.Text,
                Email = txtEmail.Text,
                Bank = txtBank.Text,
                HasFamily = family,
                HealthStatus = txtHealthStatus.Text
            };

            // Добавить материал в базу
            EmployeeRepository.Add(employee);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}
