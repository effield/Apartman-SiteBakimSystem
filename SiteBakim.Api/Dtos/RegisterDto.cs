namespace SiteBakim.Api.Dtos;

public class RegisterDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string BlockName { get; set; } = string.Empty;
    public int ApartmentNo { get; set; }
}
