using System;
using System.Windows.Forms;
using MozaikaApp.Models;
using MozaikaApp.DataAccess;


namespace mosaika_materials.Views
{
    public partial class OrderDetailForm : Form
    {
        private Order ord;
        private TextBox txtPartnerId, txtManagerId, txtProductId, txtQuantity, txtProductionTime, txtCost, txtStatus, txtDeliveryType;

        private DateTimePicker OrderDate;

        private Button btnSave, btnDelete, btnCancel;
        public OrderDetailForm(Order order)
        {
            ord = order;
            InitializeComponent_();
            LoadData();
        }

        private void InitializeComponent_()
        {
            this.Text = "Добавить материал";
            this.Size = new System.Drawing.Size(400, 400);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblPartnerId = new Label() { Text = "id_партнера:", Left = 10, Top = 20 };
            txtPartnerId = new TextBox() { Left = 120, Top = 20, Width = 250 };

            Label lblManagerId = new Label() { Text = "id_менеджера:", Left = 10, Top = 60 };
            txtManagerId = new TextBox() { Left = 120, Top = 60, Width = 250 };

            Label lblOrderDate = new Label() { Text = "дата заявки:", Left = 10, Top = 100 };
            OrderDate = new DateTimePicker() { Left = 120, Top = 100, Width = 250 };

            Label lblProductId = new Label() { Text = "id_продукции:", Left = 10, Top = 140 };
            txtProductId = new TextBox() { Left = 120, Top = 140, Width = 250, Height = 60, Multiline = true };

            Label lblQuantity = new Label() { Text = "количество:", Left = 10, Top = 210 };
            txtQuantity = new TextBox() { Left = 120, Top = 210, Width = 250 };

            Label lblProductionTime = new Label() { Text = "срок изготовления:", Left = 10, Top = 250 };
            txtProductionTime = new TextBox() { Left = 120, Top = 250, Width = 250 };

            Label lblCost = new Label() { Text = "стоимость:", Left = 10, Top = 290 };
            txtCost = new TextBox() { Left = 120, Top = 290, Width = 250 };

            Label lblStatus = new Label() { Text = "статус:", Left = 10, Top = 290 };
            txtStatus = new TextBox() { Left = 120, Top = 290, Width = 250 };

            Label lblDeliveryType = new Label() { Text = "тип доставки:", Left = 10, Top = 290 };
            txtDeliveryType = new TextBox() { Left = 120, Top = 290, Width = 250 };

            btnSave = new Button() { Text = "Сохранить", Left = 80, Width = 100, Top = 330 };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button() { Text = "Отмена", Left = 200, Width = 100, Top = 330 };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[]
            {
                lblPartnerId, txtPartnerId,
                lblManagerId, txtManagerId,
                lblOrderDate, OrderDate,
                lblProductId, txtProductId,
                lblQuantity, txtQuantity,
                lblProductionTime, txtProductionTime,
                lblCost, txtCost,
                lblStatus, txtStatus,
                lblDeliveryType, txtDeliveryType,
                btnSave, btnCancel
            });
        }
        private void LoadData()
        {
            txtPartnerId.Text = ord.PartnerId.ToString();
            txtManagerId.Text = ord.ManagerId.ToString();
            OrderDate.Value = ord.OrderDate;
            txtProductId.Text = ord.ProductId.ToString();
            txtQuantity.Text = ord.Quantity.ToString();
            txtProductionTime.Text = ord.ProductionTime.ToString();
            txtCost.Text = ord.Cost.ToString();
            txtStatus.Text = ord.Status;
            txtDeliveryType.Text = ord.DeliveryType;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtCost.Text, out decimal cost) ||
                !int.TryParse(txtPartnerId.Text, out int partnerId) ||
                !int.TryParse(txtManagerId.Text, out int managerId) ||
                !int.TryParse(txtProductId.Text, out int productId) ||
                !int.TryParse(txtQuantity.Text, out int quantity) ||
                !int.TryParse(txtProductionTime.Text, out int productionTime) ||
                !DateTime.TryParse(OrderDate.Text, out DateTime orderDate))
            {
                MessageBox.Show("Заполните числовые поля корректно");
                return;
            }

            ord.PartnerId = partnerId;
            ord.ManagerId = managerId;
            ord.OrderDate = orderDate;
            ord.ProductId = productId;
            ord.Quantity = quantity;
            ord.ProductionTime = productionTime;
            ord.Cost = cost;
            ord.Status = txtStatus.Text;
            ord.DeliveryType = txtDeliveryType.Text;

            OrderRepository.Update(ord);

            MessageBox.Show("Данные сохранены", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить заявку?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                OrderRepository.Delete(ord.Id);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }


}
