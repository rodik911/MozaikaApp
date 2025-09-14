using System;
using System.Windows.Forms;
using MozaikaApp.Models;
using MozaikaApp.DataAccess;
using Manager = MozaikaApp.Models.Manager;

namespace MozaikaApp.Views
{
    public partial class ManagerDetailForm : Form
    {
        private Manager man;

        private TextBox txtId, txtEmployeeId;
        private Button btnSave, btnDelete, btnCancel;

        public ManagerDetailForm(Manager manager)
        {
            man = manager;
            InitializeComponent_();
            LoadData();
        }

        private void InitializeComponent_()
        {
            this.Text = "Карточка менеджера";
            this.Size = new System.Drawing.Size(400, 400);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblId = new Label() { Text = "Id менеджера:", Left = 10, Top = 20 };
            txtId = new TextBox() { Left = 120, Top = 20, Width = 250 };

            Label lblEmployeeId = new Label() { Text = "Id сотрудника:", Left = 10, Top = 60 };
            txtEmployeeId = new TextBox() { Left = 120, Top = 60, Width = 250 };

            btnSave = new Button() { Text = "Сохранить", Width = 100, Left = 30, Top = 330 };
            btnSave.Click += BtnSave_Click;

            btnDelete = new Button() { Text = "Удалить", Width = 100, Left = 150, Top = 330 };
            btnDelete.Click += BtnDelete_Click;

            btnCancel = new Button() { Text = "Отмена", Width = 100, Left = 270, Top = 330 };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[]
            {
                lblId, txtId,
                lblEmployeeId, txtEmployeeId,
                btnSave, btnDelete, btnCancel
            });
        }

        private void LoadData()
        {
            txtId.Text = man.Id.ToString();
            txtEmployeeId.Text = man.EmployeeId.ToString();
            
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id) ||
                    !int.TryParse(txtEmployeeId.Text, out int employeeId)
                    )
            {
                MessageBox.Show("Заполните числовые поля корректно");
                return;
            }

            man.Id = id;
            man.EmployeeId = employeeId;


            ManagerRepository.Update(man);

            MessageBox.Show("Данные сохранены", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить менеджера?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                ManagerRepository.Delete(man.Id);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
