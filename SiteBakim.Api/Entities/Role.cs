namespace SiteBakim.Api.Entities
{
    public class Role : BaseEntity
    {
        public string Name { get; set; } = string.Empty; // "RESIDENT", "MANAGER"
        public string Description { get; set; } = string.Empty;
    }
}
