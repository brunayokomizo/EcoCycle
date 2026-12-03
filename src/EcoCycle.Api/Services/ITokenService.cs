using EcoCycle.Api.ViewModels;

namespace EcoCycle.Api.Services;

public interface ITokenService
{
    TokenResponse? CreateToken(string username, string password);
}
