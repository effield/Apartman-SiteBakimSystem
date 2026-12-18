namespace SiteBakim.Api.Dtos;

public class CreateMaintenanceDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string BlockName { get; set; } = string.Empty;
    public int ApartmentNo { get; set; }
    public string AreaType { get; set; } = "DaireIci";
    public string Category { get; set; } = "Genel";
    public string Urgency { get; set; } = "Normal";
}
