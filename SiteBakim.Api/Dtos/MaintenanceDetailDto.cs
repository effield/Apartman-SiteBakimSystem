namespace SiteBakim.Api.Dtos;

public class MaintenanceDetailDto : MaintenanceResponseDto
{
    public IReadOnlyList<NoteResponseDto> Notes { get; set; } = [];
}
