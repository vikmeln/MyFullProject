using Microsoft.AspNetCore.Identity;

namespace OnlineTechStore.Services.Interface
{
    public interface ITokenService
    {
        string CreateToken(IdentityUser user, IList<string> roles);
    }
}
