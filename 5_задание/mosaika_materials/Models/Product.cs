namespace MozaikaApp.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Article { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public float Length { get; set; }
        public float Height { get; set; }
        public float Width { get; set; }
        public float NetWeight { get; set; }
        public float GrossWeight { get; set; }
        public string Image { get; set; }
        public string QualityCertificate { get; set; }
        public string StandardNumber { get; set; }
        public int ProductionTime { get; set; }
        public decimal CostPrice { get; set; }
        public int WorkshopNumber { get; set; }
        public float LaborIntensity { get; set; }
    }
}
