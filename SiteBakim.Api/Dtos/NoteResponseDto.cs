namespace SiteBakim.Api.Dtos;

public class NoteResponseDto
{
    public int Id { get; set; }
    public int MaintenanceRequestId { get; set; }
    public int SenderUserId { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
