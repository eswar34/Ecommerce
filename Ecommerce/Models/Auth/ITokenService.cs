using Ecommerce.Models.Auth;

namespace Ecommerce.Services.Auth
{
    public interface ITokenService
    {
       public  Task<string> CreateToken(ApplicationUser user);
    }
}
