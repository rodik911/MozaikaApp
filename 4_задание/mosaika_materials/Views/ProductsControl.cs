using System.Windows.Forms;
using MozaikaApp.DataAccess;
using MozaikaApp.Controls;
using System.Drawing;

namespace MozaikaApp.Views
{
    public class ProductsControl : UserControl
    {
        private FlowLayoutPanel flowPanel;

        public ProductsControl()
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
            var products = ProductRepository.GetAll();
            flowPanel.Controls.Clear();

            foreach (var product in products)
            {
                var card = new ProductCard(product);
                flowPanel.Controls.Add(card);
            }
        }
    }
}
