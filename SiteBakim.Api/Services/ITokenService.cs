using SiteBakim.Api.Entities;

namespace SiteBakim.Api.Services;

public interface ITokenService
{
    string CreateToken(User user, string roleName);
}
