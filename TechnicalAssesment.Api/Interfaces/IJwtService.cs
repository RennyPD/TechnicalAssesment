using TechnicalAssesment.Api.Models;

namespace TechnicalAssesment.Api.Interfaces
{
    public interface IJwtService
    {
        UserToken GenerateToken(User user);
    }
}
