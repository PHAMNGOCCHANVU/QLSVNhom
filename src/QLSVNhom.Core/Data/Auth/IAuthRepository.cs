namespace QLSVNhom.Core.Data.Auth;

public interface IAuthRepository
{
    Task<AuthenticatedEmployee?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
