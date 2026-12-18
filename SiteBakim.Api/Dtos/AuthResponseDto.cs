namespace SiteBakim.Api.Dtos;

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string BlockName { get; set; } = string.Empty;
    public int? ApartmentNo { get; set; }
    public DateTime ExpiresAt { get; set; }
}
