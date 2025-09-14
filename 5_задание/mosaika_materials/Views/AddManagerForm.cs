
   using System;
using System.Windows.Forms;
using MozaikaApp.Models;
using MozaikaApp.DataAccess;

namespace MozaikaApp.Views
{
        public partial class AddManagerForm : Form
        {
            private TextBox txtId, txtEmployeeId;
            private Button btnSave, btnCancel;

            public AddManagerForm()
            {
                InitializeComponent();
            }

            private void InitializeComponent()
            {
                this.Text = "Добавить менеджера";
                this.Size = new System.Drawing.Size(400, 400);
                this.StartPosition = FormStartPosition.CenterParent;

                Label lblId = new Label() { Text = "Id менеджера:", Left = 10, Top = 20 };
                txtId = new TextBox() { Left = 120, Top = 20, Width = 250 };

                Label lblEmployeeId = new Label() { Text = "Id сотрудника:", Left = 10, Top = 60 };
                txtEmployeeId = new TextBox() { Left = 120, Top = 60, Width = 250 };

                

                btnSave = new Button() { Text = "Сохранить", Left = 80, Width = 100, Top = 330 };
                btnSave.Click += BtnSave_Click;

                btnCancel = new Button() { Text = "Отмена", Left = 200, Width = 100, Top = 330 };
                btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

                this.Controls.AddRange(new Control[]
                {
                lblId, txtId,
                lblEmployeeId, txtEmployeeId,
                btnSave, btnCancel
                });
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
                var manager = new Manager()
                {
                    Id = id,
                    EmployeeId = employeeId,
                    
                };

                // Добавить материал в базу
                ManagerRepository.Add(manager);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }


