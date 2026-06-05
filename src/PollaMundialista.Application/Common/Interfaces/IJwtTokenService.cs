using PollaMundialista.Domain.Entities;

namespace PollaMundialista.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}
