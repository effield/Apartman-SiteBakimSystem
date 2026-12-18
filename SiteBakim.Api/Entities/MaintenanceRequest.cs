namespace SiteBakim.Api.Entities
{
    public class MaintenanceRequest : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string BlockName { get; set; } = string.Empty;
        public int ApartmentNo { get; set; }
        public string AreaType { get; set; } = "DaireIci";   // DaireIci, OrtakAlan
        public string Category { get; set; } = "Genel";      // Elektrik, SuTesisati, Asansor, Isitma, Genel
        public string Urgency { get; set; } = "Normal";      // Normal, Acil
        public string Status { get; set; } = "Beklemede";    // Beklemede, Inceleniyor, Cozuldu, IptalEdildi

        public int CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; }

        public ICollection<MaintenanceNote> Notes { get; set; } = new List<MaintenanceNote>();
    }
}
