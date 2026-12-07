using EventHub.Core.Models.Auth;
using EventHub.Core.Helpers;
namespace EventHub.Core.Builders;

public sealed class AuthRequestBuilder
{
    private string _email = $"api.user.{HelperMethods.RandomId(5)}@test.com";
    private string _password = HelperMethods.RandomId(6);

    public AuthRequestBuilder WithEmail(string email)
    {
        _email = email;
        return this;
    }

    public AuthRequestBuilder WithPassword(string password)
    {
        _password = password;
        return this;
    }

    public AuthRequest Build() => new(_email, _password);
}
