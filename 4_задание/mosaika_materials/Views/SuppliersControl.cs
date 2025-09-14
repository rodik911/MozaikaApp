using System.Windows.Forms;
using MozaikaApp.DataAccess;
using MozaikaApp.Controls;
using System.Drawing;

namespace MozaikaApp.Views
{
    public class SuppliersControl : UserControl
    {
        private FlowLayoutPanel flowPanel;

        public SuppliersControl()
        {
            Initialize();
            LoadData();
        }

        private void Initialize()
        {
            flowPanel = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White
            };
            Controls.Add(flowPanel);
        }

        private void LoadData()
        {
            var suppliers = SupplierRepository.GetAll();
            flowPanel.Controls.Clear();

            foreach (var supplier in suppliers)
            {
                var card = new SupplierCard(supplier);
                flowPanel.Controls.Add(card);
            }
        }
    }
}
