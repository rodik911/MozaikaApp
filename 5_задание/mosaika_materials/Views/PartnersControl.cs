using System.Windows.Forms;
using MozaikaApp.DataAccess;
using MozaikaApp.Controls;
using System.Drawing;

namespace MozaikaApp.Views
{
    public class PartnersControl : UserControl
    {
        private FlowLayoutPanel flowPanel;

        public PartnersControl()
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
            var partners = PartnerRepository.GetAll();
            flowPanel.Controls.Clear();

            foreach (var partner in partners)
            {
                var card = new PartnerCard(partner);
                flowPanel.Controls.Add(card);
            }
        }
    }
}
