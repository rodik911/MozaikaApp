using System.Windows.Forms;
using MozaikaApp.DataAccess;
using MozaikaApp.Controls;
using System.Drawing;

namespace MozaikaApp.Views
{
    public class StaffsControl : UserControl
    {
        private FlowLayoutPanel flowPanel;

        public StaffsControl()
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
            var staffs = StaffRepository.GetAll();
            flowPanel.Controls.Clear();

            foreach (var staff in staffs)
            {
                var card = new StaffCard(staff);
                flowPanel.Controls.Add(card);
            }
        }
    }
}
