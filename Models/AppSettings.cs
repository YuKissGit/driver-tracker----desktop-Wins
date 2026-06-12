namespace DeliverySystem.Models
{
    public class AppSettings
    {
        public string CompanyAddress { get; set; } = string.Empty;
        public string GoogleMapsApiKey { get; set; } = string.Empty;
        public string Language { get; set; } = "zh-CN"; // "zh-CN" or "en"
    }
}
