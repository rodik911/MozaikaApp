using System;

namespace MozaikaApp.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string LegalAddress { get; set; }
        public string INN { get; set; }
        public string DirectorName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Quality { get; set; }
        public DateTime? StopDate { get; set; }
    }
}
