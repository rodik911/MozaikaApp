using System;
using System.Windows.Forms;
using MozaikaApp.Models;
using MozaikaApp.DataAccess;

namespace MozaikaApp.Views
{
    public partial class AddMaterialForm : Form
    {
        private TextBox txtName, txtType, txtUnit, txtDescription, txtCost, txtStock, txtMinQty;
        private Button btnSave, btnCancel;

        public AddMaterialForm()
        {
            InitializeComponent_();
        }

        private void InitializeComponent_()
        {
            this.Text = "Добавить материал";
            this.Size = new System.Drawing.Size(400, 400);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblName = new Label() { Text = "Наименование:", Left = 10, Top = 20 };
            txtName = new TextBox() { Left = 120, Top = 20, Width = 250 };

            Label lblType = new Label() { Text = "Тип:", Left = 10, Top = 60 };
            txtType = new TextBox() { Left = 120, Top = 60, Width = 250 };

            Label lblUnit = new Label() { Text = "Единица измерения:", Left = 10, Top = 100 };
            txtUnit = new TextBox() { Left = 120, Top = 100, Width = 250 };

            Label lblDesc = new Label() { Text = "Описание:", Left = 10, Top = 140 };
            txtDescription = new TextBox() { Left = 120, Top = 140, Width = 250, Height = 60, Multiline = true };

            Label lblCost = new Label() { Text = "Стоимость:", Left = 10, Top = 210 };
            txtCost = new TextBox() { Left = 120, Top = 210, Width = 250 };

            Label lblStock = new Label() { Text = "Количество на складе:", Left = 10, Top = 250 };
            txtStock = new TextBox() { Left = 120, Top = 250, Width = 250 };

            Label lblMinQty = new Label() { Text = "Минимальное количество:", Left = 10, Top = 290 };
            txtMinQty = new TextBox() { Left = 120, Top = 290, Width = 250 };

            btnSave = new Button() { Text = "Сохранить", Left = 80, Width = 100, Top = 330 };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button() { Text = "Отмена", Left = 200, Width = 100, Top = 330 };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[]
            {
                lblName, txtName,
                lblType, txtType,
                lblUnit, txtUnit,
                lblDesc, txtDescription,
                lblCost, txtCost,
                lblStock, txtStock,
                lblMinQty, txtMinQty,
                btnSave, btnCancel
            });
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация и добавление в БД
            if (!decimal.TryParse(txtCost.Text, out decimal cost) ||
                !int.TryParse(txtStock.Text, out int stock) ||
                !int.TryParse(txtMinQty.Text, out int minQty))
            {
                MessageBox.Show("Заполните числовые поля корректно");
                return;
            }

            var material = new Material()
            {
                Name = txtName.Text,
                Type = txtType.Text,
                Unit = txtUnit.Text,
                Description = txtDescription.Text,
                Cost = cost,
                StockQuantity = stock,
                MinQuantity = minQty
            };

            // Добавить материал в базу
            MaterialRepository.Add(material);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
