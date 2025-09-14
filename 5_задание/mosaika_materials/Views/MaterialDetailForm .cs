using System;
using System.Windows.Forms;
using MozaikaApp.Models;
using MozaikaApp.DataAccess;
using Material = MozaikaApp.Models.Material;

namespace MozaikaApp.Views
{
    public partial class MaterialDetailForm : Form
    {
        private Material mat;

        private TextBox txtName, txtType, txtUnit, txtDescription, txtCost, txtStock, txtMinQty, txtReserv;
        private Button btnSave, btnDelete, btnCancel;

        public MaterialDetailForm(Material material)
        {
            mat = material;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Карточка материала";
            this.Size = new System.Drawing.Size(450, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblName = new Label() { Text = "Наименование:", Left = 10, Top = 20 };
            txtName = new TextBox() { Left = 140, Top = 18, Width = 250 };

            Label lblType = new Label() { Text = "Тип:", Left = 10, Top = 60 };
            txtType = new TextBox() { Left = 140, Top = 58, Width = 250 };

            Label lblUnit = new Label() { Text = "Единица измерения:", Left = 10, Top = 100 };
            txtUnit = new TextBox() { Left = 140, Top = 98, Width = 250 };

            Label lblDescription = new Label() { Text = "Описание:", Left = 10, Top = 140 };
            txtDescription = new TextBox() { Left = 140, Top = 138, Width = 250, Height = 60, Multiline = true };

            Label lblCost = new Label() { Text = "Стоимость:", Left = 10, Top = 210 };
            txtCost = new TextBox() { Left = 140, Top = 208, Width = 250 };

            Label lblStock = new Label() { Text = "На складе:", Left = 10, Top = 250 };
            txtStock = new TextBox() { Left = 140, Top = 248, Width = 250 };

            Label lblMinQty = new Label() { Text = "Минимальное кол-во:", Left = 10, Top = 290, Width = 120};
            txtMinQty = new TextBox() { Left = 140, Top = 288, Width = 250 };

            Label lblReserv = new Label() { Text = "В резерве:", Left = 10, Top = 330 };
            txtReserv = new TextBox() { Left = 140, Top = 328, Width = 250 };

            btnSave = new Button() { Text = "Сохранить", Width = 100, Left = 30, Top = 390 };
            btnSave.Click += BtnSave_Click;

            btnDelete = new Button() { Text = "Удалить", Width = 100, Left = 150, Top = 390 };
            btnDelete.Click += BtnDelete_Click;

            btnCancel = new Button() { Text = "Отмена", Width = 100, Left = 270, Top = 390 };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[]
            {
                lblName, txtName,
                lblType, txtType,
                lblUnit, txtUnit,
                lblDescription, txtDescription,
                lblCost, txtCost,
                lblStock, txtStock,
                lblMinQty, txtMinQty,
                lblReserv, txtReserv,
                btnSave, btnDelete, btnCancel
            });
        }

        private void LoadData()
        {
            txtName.Text = mat.Name;
            txtType.Text = mat.Type;
            txtUnit.Text = mat.Unit;
            txtDescription.Text = mat.Description;
            txtCost.Text = mat.Cost.ToString();
            txtStock.Text = mat.StockQuantity.ToString();
            txtMinQty.Text = mat.MinQuantity.ToString();
            txtReserv.Text = mat.Reserv.ToString();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtCost.Text, out decimal cost) ||
                !int.TryParse(txtStock.Text, out int stock) ||
                !int.TryParse(txtMinQty.Text, out int minQty))
            {
                MessageBox.Show("Поля Стоимость, На складе и Минимальное количество должны быть числами", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            mat.Name = txtName.Text;
            mat.Type = txtType.Text;
            mat.Unit = txtUnit.Text;
            mat.Description = txtDescription.Text;
            mat.Cost = cost;
            mat.StockQuantity = stock;
            mat.MinQuantity = minQty;

            MaterialRepository.Update(mat);

            MessageBox.Show("Данные сохранены", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить материал?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                MaterialRepository.Delete(mat.Id);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
