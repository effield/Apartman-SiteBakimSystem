namespace SiteBakim.Api.Entities
{
    public class MaintenanceNote : BaseEntity
    {
        public int MaintenanceRequestId { get; set; }
        public MaintenanceRequest? MaintenanceRequest { get; set; }

        public int SenderUserId { get; set; }
        public User? SenderUser { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
