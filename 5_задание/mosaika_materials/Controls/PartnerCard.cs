using System;
using System.Drawing;
using System.Windows.Forms;
using mosaika_materials.Views;
using MozaikaApp.Models;

namespace MozaikaApp.Controls
{
    public class PartnerCard : UserControl
    {
        private Partner partner;

        public PartnerCard(Partner partner)
        {
            this.partner = partner;
            Setup();
            
        }
        
        private void Setup()
        {
            this.BackColor = ColorTranslator.FromHtml("#ABCFCE");
            this.Size = new Size(320, 140);
            this.Padding = new Padding(10);
            this.Margin = new Padding(10);

            Label lblName = new Label()
            {
                Text = partner.Name,
                ForeColor = ColorTranslator.FromHtml("#546F94"),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 10)
            };

            Label lblType = new Label()
            {
                Text = $"Тип: {partner.Type}",
                Location = new Point(10, 40),
                AutoSize = true
            };

            Label lblContact = new Label()
            {
                Text = $"Телефон: {partner.Phone}, Email: {partner.Email}",
                Location = new Point(10, 60),
                Size = new Size(300, 30)
            };

            Label lblAddress = new Label()
            {
                Text = $"Адрес: {partner.LegalAddress}",
                Location = new Point(10, 95),
                Size = new Size(300, 30)
            };

            this.Controls.AddRange(new Control[] { lblName, lblType, lblContact, lblAddress });
        }
    }
}
