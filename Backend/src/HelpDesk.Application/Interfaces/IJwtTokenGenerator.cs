using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}